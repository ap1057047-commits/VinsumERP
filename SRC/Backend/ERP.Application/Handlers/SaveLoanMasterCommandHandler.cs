using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace ERP.Application.Handlers
{
    public class SaveLoanMasterCommand : IRequest<object>
    {
        public LoanMasterDto Data { get; set; }
    }

    public class SaveLoanMasterCommandHandler : IRequestHandler<SaveLoanMasterCommand, object>
    {
        private readonly OracleDbContext _context;

        public SaveLoanMasterCommandHandler(OracleDbContext context)
        {
            _context = context;
        }

        public async Task<object> Handle(SaveLoanMasterCommand request, CancellationToken cancellationToken)
        {
            var data = request.Data;
            if (string.IsNullOrEmpty(data.LoanName))
                return new { Success = false, Message = "Loan Name is required" };

            try
            {
                if (data.LoanId == 0)
                {
                    // INSERT
                    decimal newIdDecimal = 101; 
                    var conn = _context.Database.GetDbConnection();
                    bool wasOpen = conn.State == ConnectionState.Open;
                    if (!wasOpen) await conn.OpenAsync(cancellationToken);

                    try
                    {
                        using (var cmd = conn.CreateCommand())
                        {
                            // Using Oracle specific syntax
                            cmd.CommandText = "SELECT NVL(MAX(LOAN_ID), 100) + 1 FROM HRM_LOAN_TYPE WHERE DIV_CODE = :divCode";
                             var pDiv = cmd.CreateParameter();
                            pDiv.ParameterName = "divCode";
                            pDiv.Value = data.DivCode;
                            cmd.Parameters.Add(pDiv);

                            var scalarResult = await cmd.ExecuteScalarAsync(cancellationToken);
                            if (scalarResult != null && scalarResult != DBNull.Value)
                            {
                                 newIdDecimal = Convert.ToDecimal(scalarResult);
                            }
                        }
                    }
                    finally
                    {
                       if (!wasOpen) await conn.CloseAsync();
                    }
                    
                    int newId = (int)newIdDecimal;

                    string insertSql = @"
                        INSERT INTO HRM_LOAN_TYPE (
                            DIV_CODE, LOAN_ID, LOAN_TYPE, LOAN_DESC, MAX_LIMIT, VALID, AUD_USER, AUD_DATE
                        ) VALUES (
                            :divCode, :loanId, :loanShortName, :loanName, :maxAmount, :valid, :userName, SYSDATE
                        )";

                    var parameters = new[]
                    {
                        new OracleParameter("divCode", data.DivCode),
                        new OracleParameter("loanId", newId),
                        new OracleParameter("loanShortName", data.LoanShortName?.ToUpper() ?? (object)DBNull.Value),
                        new OracleParameter("loanName", data.LoanName?.ToUpper() ?? (object)DBNull.Value),
                        new OracleParameter("maxAmount", data.MaxAmount),
                        new OracleParameter("valid", data.Valid ?? "VL"),
                        new OracleParameter("userName", "ADMIN") 
                    };

                    await _context.Database.ExecuteSqlRawAsync(insertSql, parameters, cancellationToken);
                    return new { Success = true, Message = "Loan created successfully" };
                }
                else
                {
                    // UPDATE
                    string updateSql = @"
                        UPDATE HRM_LOAN_TYPE 
                        SET LOAN_TYPE = :loanShortName,
                            LOAN_DESC = :loanName,
                            MAX_LIMIT = :maxAmount,
                            VALID = :valid,
                            LAST_UPD_USER = :userName,
                            LAST_UPD_DATE = SYSDATE
                        WHERE LOAN_ID = :loanId AND DIV_CODE = :divCode";

                     var parameters = new[]
                    {
                        new OracleParameter("loanShortName", data.LoanShortName?.ToUpper() ?? (object)DBNull.Value),
                        new OracleParameter("loanName", data.LoanName?.ToUpper() ?? (object)DBNull.Value),
                        new OracleParameter("maxAmount", data.MaxAmount),
                        new OracleParameter("valid", data.Valid ?? "VL"),
                        new OracleParameter("userName", "ADMIN"),
                        new OracleParameter("loanId", data.LoanId),
                        new OracleParameter("divCode", data.DivCode)
                    };

                    await _context.Database.ExecuteSqlRawAsync(updateSql, parameters, cancellationToken);
                    return new { Success = true, Message = "Loan updated successfully" };
                }
            }
            catch (Exception ex)
            {
                return new { Success = false, Message = ex.Message };
            }
        }
    }
}
