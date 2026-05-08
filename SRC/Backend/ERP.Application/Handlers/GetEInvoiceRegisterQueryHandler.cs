using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class GetEInvoiceRegisterQueryHandler
    {
        private readonly ERPContext _context;

        public GetEInvoiceRegisterQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<ApiResponseDto<List<EInvoiceRegisterDto>>> Handle(GetEInvoiceRegisterQuery query)
        {
            try
            {
                // Validations
                if (query.FromDate == DateTime.MinValue)
                {
                    return new ApiResponseDto<List<EInvoiceRegisterDto>>
                    {
                        Success = false,
                        Message = "Validation: Please select From Date!"
                    };
                }

                if (query.ToDate == DateTime.MinValue)
                {
                    return new ApiResponseDto<List<EInvoiceRegisterDto>>
                    {
                        Success = false,
                        Message = "Validation: Please select To Date!"
                    };
                }

                var eInvoices = new List<EInvoiceRegisterDto>();

                var sql = @"
                    SELECT 
                        A.GROUPINVNUMBER,
                        A.BRANCH,
                        FORMAT(A.INVOICEDATE,'dd-MMM-yyyy') INVOICEDATE,
                        FORMAT(B.ACKDT,'dd-MMM-yyyy hh:mm:ss tt') EINVOICEDATE,
                        A.INVOICE_TYPE,
                        A.CUSTOMERCODE,
                        A.CUSTOMERNAME,
                        A.BILLAMOUNT,
                        A.TAX1,
                        A.TAX2,
                        A.TAX3,
                        A.TOTALAMOUNT,
                        B.ACKNO,
                        B.EINVOICEPDF,
                        B.IRN
                    FROM BILLHEADER_EINVOICE B WITH(NOLOCK)
                    JOIN BILLHEADER A WITH(NOLOCK) ON (B.GROUPINVNUMBER = A.GROUPINVNUMBER)
                    WHERE CAST(A.INVOICEDATE AS DATE) BETWEEN @FromDate AND @ToDate
                    ORDER BY A.GROUPINVNUMBER";

                using (var command = _context.Database.GetDbConnection().CreateCommand())
                {
                    command.CommandText = sql;
                    command.Parameters.Add(new SqlParameter("@FromDate", query.FromDate.Date));
                    command.Parameters.Add(new SqlParameter("@ToDate", query.ToDate.Date));

                    await _context.Database.OpenConnectionAsync();

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            eInvoices.Add(new EInvoiceRegisterDto
                            {
                                GroupInvNumber = reader["GROUPINVNUMBER"]?.ToString(),
                                Branch = reader["BRANCH"]?.ToString(),
                                InvoiceDate = reader["INVOICEDATE"]?.ToString(),
                                EInvoiceDate = reader["EINVOICEDATE"]?.ToString(),
                                InvoiceType = reader["INVOICE_TYPE"]?.ToString(),
                                CustomerCode = reader["CUSTOMERCODE"]?.ToString(),
                                CustomerName = reader["CUSTOMERNAME"]?.ToString(),
                                BillAmount = reader["BILLAMOUNT"] != DBNull.Value ? Convert.ToDecimal(reader["BILLAMOUNT"]) : 0,
                                Tax1 = reader["TAX1"] != DBNull.Value ? Convert.ToDecimal(reader["TAX1"]) : 0,
                                Tax2 = reader["TAX2"] != DBNull.Value ? Convert.ToDecimal(reader["TAX2"]) : 0,
                                Tax3 = reader["TAX3"] != DBNull.Value ? Convert.ToDecimal(reader["TAX3"]) : 0,
                                TotalAmount = reader["TOTALAMOUNT"] != DBNull.Value ? Convert.ToDecimal(reader["TOTALAMOUNT"]) : 0,
                                AckNo = reader["ACKNO"]?.ToString(),
                                EInvoicePdf = reader["EINVOICEPDF"]?.ToString(),
                                IRN = reader["IRN"]?.ToString()
                            });
                        }
                    }

                    await _context.Database.CloseConnectionAsync();
                }

                return new ApiResponseDto<List<EInvoiceRegisterDto>>
                {
                    Success = true,
                    Data = eInvoices,
                    Message = eInvoices.Count > 0 
                        ? "E-Invoice register retrieved successfully." 
                        : "No records found for the selected date range."
                };
            }
            catch (Exception ex)
            {
                return new ApiResponseDto<List<EInvoiceRegisterDto>>
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }
    }
}