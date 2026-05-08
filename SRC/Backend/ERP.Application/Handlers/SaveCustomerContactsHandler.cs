using ERP.Application.Commands;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Handlers
{
    public class SaveCustomerContactsHandler : IRequestHandler<SaveCustomerContactsCommand, bool>
    {
        private readonly ERPContext _dbContext;

        public SaveCustomerContactsHandler(ERPContext dbContext) => _dbContext = dbContext;

        public async Task<bool> Handle(SaveCustomerContactsCommand request, CancellationToken ct)
        {
            var conn = _dbContext.Database.GetDbConnection();
            await conn.OpenAsync(ct);
            using var tx = conn.BeginTransaction();

            try
            {
                foreach (var row in request.Rows)
                {
                    // Only process new rows
                    if (row.NEWLINE != "Y")
                        continue;

                    // Skip completely empty new rows
                    if (string.IsNullOrWhiteSpace(row.NAME) &&
                        string.IsNullOrWhiteSpace(row.MOBILE_NO) &&
                        string.IsNullOrWhiteSpace(row.SITTING_CITY))
                        continue;

                    // ---- CITY VALIDATION (like old CityMaster check) ----
                    if (!string.IsNullOrWhiteSpace(row.SITTING_CITY))
                    {
                        using var cityCmd = conn.CreateCommand();
                        cityCmd.Transaction = tx;
                        cityCmd.CommandText = @"
                    SELECT 1 
                    FROM CityMaster 
                    WHERE CityName = @CityName AND IsActive = 'Y'";

                        var cityCheckParam = cityCmd.CreateParameter();
                        cityCheckParam.ParameterName = "@CityName";
                        cityCheckParam.Value = row.SITTING_CITY.Trim();
                        cityCmd.Parameters.Add(cityCheckParam);

                        var cityResult = await cityCmd.ExecuteScalarAsync(ct);

                        if (cityResult == null)
                            throw new Exception("Validation: Cityname Not Registered!");
                    }

                    // ---- NAME VALIDATION ----
                    if (string.IsNullOrWhiteSpace(row.NAME))
                        throw new Exception("Validation: Please Enter Name !");

                    // ---- MOBILE VALIDATION ----
                    if (string.IsNullOrWhiteSpace(row.MOBILE_NO) || row.MOBILE_NO.Length != 10)
                        throw new Exception("Validation: Please Check Data for Mobile Number !");

                    // ---- INSERT WITH NOT EXISTS (mobile uniqueness) ----
                    using var cmd = conn.CreateCommand();
                    cmd.Transaction = tx;
                    cmd.CommandText = @"
                INSERT INTO CUSTOMER_CONTACT_INFO (
                    CUSTOMER_CODE, NAME, DESIGNATION,
                    SITTING_CITY, SITTING_ADDRESS,
                    EMAIL, MOBILE_NO, REMARKS,
                    CREATED_BY, CREATED_ON
                )
                SELECT @CustomerCode, @Name, @Designation,
                       @SittingCity, @SittingAddress,
                       @Email, @MobileNo, @Remarks,
                       @UserCode, GETDATE()
                WHERE NOT EXISTS (
                    SELECT 1 
                    FROM CUSTOMER_CONTACT_INFO 
                    WHERE MOBILE_NO = @MobileNo
                )";

                    var pCustomer = cmd.CreateParameter();
                    pCustomer.ParameterName = "@CustomerCode";
                    pCustomer.Value = request.CustomerCode;
                    cmd.Parameters.Add(pCustomer);

                    var pName = cmd.CreateParameter();
                    pName.ParameterName = "@Name";
                    pName.Value = row.NAME ?? string.Empty;
                    cmd.Parameters.Add(pName);

                    var pDesignation = cmd.CreateParameter();
                    pDesignation.ParameterName = "@Designation";
                    pDesignation.Value = row.DESIGNATION ?? string.Empty;
                    cmd.Parameters.Add(pDesignation);

                    var pSittingCity = cmd.CreateParameter();
                    pSittingCity.ParameterName = "@SittingCity";
                    pSittingCity.Value = row.SITTING_CITY ?? string.Empty;
                    cmd.Parameters.Add(pSittingCity);

                    var pAddress = cmd.CreateParameter();
                    pAddress.ParameterName = "@SittingAddress";
                    pAddress.Value = row.SITTING_ADDRESS ?? string.Empty;
                    cmd.Parameters.Add(pAddress);

                    var pEmail = cmd.CreateParameter();
                    pEmail.ParameterName = "@Email";
                    pEmail.Value = row.EMAIL ?? string.Empty;
                    cmd.Parameters.Add(pEmail);

                    var pMobile = cmd.CreateParameter();
                    pMobile.ParameterName = "@MobileNo";
                    pMobile.Value = row.MOBILE_NO ?? string.Empty;
                    cmd.Parameters.Add(pMobile);

                    var pRemarks = cmd.CreateParameter();
                    pRemarks.ParameterName = "@Remarks";
                    pRemarks.Value = row.REMARKS ?? string.Empty;
                    cmd.Parameters.Add(pRemarks);

                    var pUser = cmd.CreateParameter();
                    pUser.ParameterName = "@UserCode";
                    pUser.Value = request.UserCode;
                    cmd.Parameters.Add(pUser);

                    int affected = await cmd.ExecuteNonQueryAsync(ct);

                    if (affected == 0)
                        throw new Exception($"Mobile Number {row.MOBILE_NO} already Exists");
                }

                tx.Commit();
                return true;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }
    }
}
