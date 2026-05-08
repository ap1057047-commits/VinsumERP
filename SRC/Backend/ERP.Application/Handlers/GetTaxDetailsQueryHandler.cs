using Microsoft.EntityFrameworkCore;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class GetTaxDetailsQueryHandler
    {
        private readonly ERPContext _context;

        public GetTaxDetailsQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<ApiResponseDto<List<TaxDto>>> Handle(GetTaxDetailsQuery query)
        {
            try
            {
                // Validate GSTIN
                if (!string.IsNullOrWhiteSpace(query.CustomerGSTIN) && query.CustomerGSTIN.Trim().Length != 15)
                {
                    return new ApiResponseDto<List<TaxDto>>
                    {
                        Success = false,
                        Message = "Error: Please check customer GSTIN!"
                    };
                }

                // Extract SAC code from mode
                var modeParts = query.Mode.Split('-');
                if (modeParts.Length != 3)
                {
                    return new ApiResponseDto<List<TaxDto>>
                    {
                        Success = false,
                        Message = "Error: Please select valid mode!"
                    };
                }

                string sac = modeParts[2].Trim();
                string taxCheck = BuildTaxCheck(query, sac);
                bool isUnregistered = DetermineUnregistered(query, sac);

                var taxes = new List<TaxDto>();
                string sql = BuildTaxQuery(sac, taxCheck, isUnregistered);

                using (var command = _context.Database.GetDbConnection().CreateCommand())
                {
                    command.CommandText = sql;

                    await _context.Database.OpenConnectionAsync();

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            taxes.Add(new TaxDto
                            {
                                TextData = reader["TextData"]?.ToString(),
                                ValueData = reader["ValueData"]?.ToString()
                            });
                        }
                    }

                    await _context.Database.CloseConnectionAsync();
                }

                return new ApiResponseDto<List<TaxDto>>
                {
                    Success = true,
                    Data = taxes,
                    Message = "Tax details retrieved successfully."
                };
            }
            catch (Exception ex)
            {
                return new ApiResponseDto<List<TaxDto>>
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }

        private bool DetermineUnregistered(GetTaxDetailsQuery query, string sac)
        {
            if (string.IsNullOrWhiteSpace(query.CustomerGSTIN) || query.CustomerGSTIN.Trim().Length != 15)
            {
                if (sac == "996791" || sac == "996511")
                {
                    return true;
                }
            }
            return false;
        }

        private string BuildTaxCheck(GetTaxDetailsQuery query, string sac)
        {
            string taxCheck = "";

            var originParts = query.Origin?.Split('-');
            var destinationParts = query.Destination?.Split('-');
            var basisParts = query.Basis?.Split('-');

            // Check if we have valid GSTIN and location data
            if (destinationParts?.Length == 3 && originParts?.Length == 3 &&
                !string.IsNullOrWhiteSpace(query.CustomerGSTIN) && query.CustomerGSTIN.Trim().Length == 15)
            {
                string basisCode = basisParts?[0]?.Trim() ?? "";

                if (basisCode == "FOD")
                {
                    // Compare destination GSTIN with customer GSTIN
                    if (destinationParts[2].Trim().Substring(0, 2) != query.CustomerGSTIN.Trim().Substring(0, 2))
                    {
                        taxCheck = " Tax1_Per!=0 ";
                    }
                    else
                    {
                        taxCheck = " Tax3_Per!=0 ";
                    }
                }
                else
                {
                    // Compare origin GSTIN with customer GSTIN
                    if (originParts[2].Trim().Substring(0, 2) != query.CustomerGSTIN.Trim().Substring(0, 2))
                    {
                        taxCheck = " Tax1_Per!=0 ";
                    }
                    else
                    {
                        taxCheck = " Tax3_Per!=0 ";
                    }
                }
            }
            else
            {
                // For unregistered customers or specific SAC codes
                if (sac == "996791" || sac == "996511")
                {
                    taxCheck = " Tax1_Per=0 and Tax3_Per=0 ";
                }
                else
                {
                    string basisCode = basisParts?[0]?.Trim() ?? "";

                    if (basisCode == "FOD")
                    {
                        if (query.ToState?.Trim() != query.CustState?.Trim())
                        {
                            taxCheck = " Tax3_Per!=0 ";
                        }
                        else
                        {
                            taxCheck = " Tax1_Per!=0 ";
                        }
                    }
                    else
                    {
                        if (query.FromState?.Trim() != query.CustState?.Trim())
                        {
                            taxCheck = " Tax3_Per!=0 ";
                        }
                        else
                        {
                            taxCheck = " Tax1_Per!=0 ";
                        }
                    }
                }
            }

            return taxCheck;
        }

        private string BuildTaxQuery(string sac, string taxCheck, bool isUnregistered)
        {
            string sql;

            if (isUnregistered)
            {
                sql = $@"
                    SELECT 
                        (CASE WHEN ISNULL(Tax1_Per,0) <= 0 AND ISNULL(Tax2_Per,0) <= 0 AND ISNULL(Tax3_Per,0) <= 0 THEN '0 %'
                        ELSE (CASE WHEN ISNULL(Tax1_Per,0) > 0 THEN CONCAT(Tax1_Desc, ': ', Tax1_Per, '%') ELSE '' END) +
                        (CASE WHEN ISNULL(Tax2_Per,0) > 0 THEN CONCAT((CASE WHEN ISNULL(Tax1_Per,0) > 0 THEN ', ' ELSE '' END), Tax2_Desc, ': ', Tax2_Per, '%') ELSE '' END) +
                        (CASE WHEN ISNULL(Tax3_Per,0) > 0 THEN CONCAT((CASE WHEN ISNULL(Tax2_Per,0) > 0 THEN ', ' ELSE '' END), Tax3_Desc, ': ', Tax3_Per, '%') ELSE '' END) 
                        END) as TextData,
                        CONCAT(Tax1_Desc, '|', Tax1_Per, '|', Tax1_Column_Name, '|', Tax1_Account_Code, ',', 
                               Tax2_Desc, '|', Tax2_Per, '|', Tax2_Column_Name, '|', Tax2_Account_Code, ',', 
                               Tax3_Desc, '|', Tax3_Per, '|', Tax3_Column_Name, '|', Tax3_Account_Code) as ValueData
                    FROM TaxMaster 
                    WHERE CAST(GETDATE() AS DATE) BETWEEN Effect_From_Date AND ISNULL(Effect_To_Date, CAST(GETDATE() AS DATE))
                        AND {taxCheck}";
            }
            else
            {
                sql = $@"
                    SELECT 
                        (CASE WHEN ISNULL(Tax1_Per,0) <= 0 AND ISNULL(Tax2_Per,0) <= 0 AND ISNULL(Tax3_Per,0) <= 0 THEN '0 %'
                        ELSE (CASE WHEN ISNULL(Tax1_Per,0) > 0 THEN CONCAT(Tax1_Desc, ': ', Tax1_Per, '%') ELSE '' END) +
                        (CASE WHEN ISNULL(Tax2_Per,0) > 0 THEN CONCAT((CASE WHEN ISNULL(Tax1_Per,0) > 0 THEN ', ' ELSE '' END), Tax2_Desc, ': ', Tax2_Per, '%') ELSE '' END) +
                        (CASE WHEN ISNULL(Tax3_Per,0) > 0 THEN CONCAT((CASE WHEN ISNULL(Tax2_Per,0) > 0 THEN ', ' ELSE '' END), Tax3_Desc, ': ', Tax3_Per, '%') ELSE '' END) 
                        END) as TextData,
                        CONCAT(Tax1_Desc, '|', Tax1_Per, '|', Tax1_Column_Name, '|', Tax1_Account_Code, ',', 
                               Tax2_Desc, '|', Tax2_Per, '|', Tax2_Column_Name, '|', Tax2_Account_Code, ',', 
                               Tax3_Desc, '|', Tax3_Per, '|', Tax3_Column_Name, '|', Tax3_Account_Code) as ValueData
                    FROM TaxMaster 
                    WHERE ISNULL(SAC, '-') LIKE '%{sac}%' 
                        AND CAST(GETDATE() AS DATE) BETWEEN Effect_From_Date AND ISNULL(Effect_To_Date, CAST(GETDATE() AS DATE))
                        AND CONCAT(Tax1_Desc, '|', Tax1_Per, '|', Tax1_Column_Name, '|', Tax1_Account_Code, ',', 
                                   Tax2_Desc, '|', Tax2_Per, '|', Tax2_Column_Name, '|', Tax2_Account_Code, ',', 
                                   Tax3_Desc, '|', Tax3_Per, '|', Tax3_Column_Name, '|', Tax3_Account_Code) 
                        IN (SELECT CONCAT(Tax1_Desc, '|', Tax1_Per, '|', Tax1_Column_Name, '|', Tax1_Account_Code, ',', 
                                          Tax2_Desc, '|', Tax2_Per, '|', Tax2_Column_Name, '|', Tax2_Account_Code, ',', 
                                          Tax3_Desc, '|', Tax3_Per, '|', Tax3_Column_Name, '|', Tax3_Account_Code) 
                            FROM TaxMaster 
                            WHERE ISNULL(SAC, '-') LIKE '%{sac}%' 
                                AND CAST(GETDATE() AS DATE) BETWEEN Effect_From_Date AND ISNULL(Effect_To_Date, CAST(GETDATE() AS DATE)) 
                                AND {taxCheck})";
            }

            return sql;
        }
    }
}