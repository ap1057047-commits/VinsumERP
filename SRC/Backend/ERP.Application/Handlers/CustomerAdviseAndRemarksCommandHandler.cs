using ERP.Application.DTOs;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ERP.Application.Commands;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class CustomerAdviseAndRemarksCommandHandler
    {
        private readonly ERPContext _context;

        public CustomerAdviseAndRemarksCommandHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<CommandResultDto> SaveCustomerAdviseRemarks(
            SaveCustomerAdviseRemarksDto request, 
            string userCode)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            
            try
            {
                var selectedItems = request.Items.Where(x => x.IsSelected).ToList();
                
                if (!selectedItems.Any())
                {
                    return new CommandResultDto 
                    { 
                        Success = false, 
                        ErrorMessage = "Validation: Please select at least one row!" 
                    };
                }

                foreach (var item in selectedItems)
                {
                    var sql = @"UPDATE CUSTOMER_ADVICE_REMARKS 
                                SET ADVICE_AMT = @AdviceAmount,
                                    OUTSTANDING_REMARKS = @OutstandingRemarks,
                                    COLLECTION_REMARKS = @CollectionRemarks,
                                    UNSUBMITTED_REMARKS = @UnsubmittedRemarks,
                                    MODIFY_BY = @ModifyBy,
                                    MODIFY_DATE = GETDATE()
                                WHERE CUSTOMER_CODE = @CustomerCode 
                                AND BRANCH_CODE = @BranchCode";

                    var parameters = new[]
                    {
                        new SqlParameter("@AdviceAmount", item.AdviceAmount ?? (object)DBNull.Value),
                        new SqlParameter("@OutstandingRemarks", item.OutstandingRemarks ?? string.Empty),
                        new SqlParameter("@CollectionRemarks", item.CollectionRemarks ?? string.Empty),
                        new SqlParameter("@UnsubmittedRemarks", item.UnsubmittedRemarks ?? string.Empty),
                        new SqlParameter("@ModifyBy", userCode),
                        new SqlParameter("@CustomerCode", item.CustomerCode),
                        new SqlParameter("@BranchCode", item.BranchCode)
                    };

                    var rowsAffected = await _context.Database.ExecuteSqlRawAsync(sql, parameters);

                    if (rowsAffected == 0)
                    {
                        var insertSql = @"INSERT INTO CUSTOMER_ADVICE_REMARKS 
                                         (CUSTOMER_CODE, ADVICE_AMT, OUTSTANDING_REMARKS, 
                                          COLLECTION_REMARKS, UNSUBMITTED_REMARKS, 
                                          CREATED_BY, CREATED_DATE, BRANCH_CODE)
                                         VALUES 
                                         (@CustomerCode, @AdviceAmount, @OutstandingRemarks,
                                          @CollectionRemarks, @UnsubmittedRemarks,
                                          @CreatedBy, GETDATE(), @BranchCode)";

                        var insertParameters = new[]
                        {
                            new SqlParameter("@CustomerCode", item.CustomerCode),
                            new SqlParameter("@AdviceAmount", item.AdviceAmount ?? (object)DBNull.Value),
                            new SqlParameter("@OutstandingRemarks", item.OutstandingRemarks ?? string.Empty),
                            new SqlParameter("@CollectionRemarks", item.CollectionRemarks ?? string.Empty),
                            new SqlParameter("@UnsubmittedRemarks", item.UnsubmittedRemarks ?? string.Empty),
                            new SqlParameter("@CreatedBy", userCode),
                            new SqlParameter("@BranchCode", item.BranchCode)
                        };

                        await _context.Database.ExecuteSqlRawAsync(insertSql, insertParameters);
                    }
                }

                await transaction.CommitAsync();
                return new CommandResultDto { Success = true };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new CommandResultDto 
                { 
                    Success = false, 
                    ErrorMessage = ex.Message.Replace("'", "").Replace("\"", "'")
                                              .Replace("\r", "\\r").Replace("\n", "\\n")
                };
            }
        }

        public async Task<CommandResultDto> DeleteCustomerAdviseRemarks(
            DeleteCustomerAdviseRemarksDto request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            
            try
            {
                var selectedItems = request.Items.Where(x => x.IsSelected).ToList();
                
                if (!selectedItems.Any())
                {
                    return new CommandResultDto 
                    { 
                        Success = false, 
                        ErrorMessage = "Validation: Please select at least one row!" 
                    };
                }

                foreach (var item in selectedItems)
                {
                    var sql = @"DELETE FROM CUSTOMER_ADVICE_REMARKS 
                               WHERE CUSTOMER_CODE = @CustomerCode 
                               AND BRANCH_CODE = @BranchCode";

                    var parameters = new[]
                    {
                        new SqlParameter("@CustomerCode", item.CustomerCode),
                        new SqlParameter("@BranchCode", item.BranchCode)
                    };

                    await _context.Database.ExecuteSqlRawAsync(sql, parameters);
                }

                await transaction.CommitAsync();
                return new CommandResultDto { Success = true };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new CommandResultDto 
                { 
                    Success = false, 
                    ErrorMessage = ex.Message.Replace("'", "").Replace("\"", "'")
                                              .Replace("\r", "\\r").Replace("\n", "\\n")
                };
            }
        }

        public async Task<CommandResultDto> ClearAllData()
        {
            try
            {
                var backupSql = @"INSERT INTO CUSTOMER_ADVICE_REMARKS_HISTORY 
                                 SELECT * FROM CUSTOMER_ADVICE_REMARKS";
                await _context.Database.ExecuteSqlRawAsync(backupSql);

                var truncateSql = @"TRUNCATE TABLE CUSTOMER_ADVICE_REMARKS";
                await _context.Database.ExecuteSqlRawAsync(truncateSql);

                return new CommandResultDto { Success = true };
            }
            catch (Exception ex)
            {
                return new CommandResultDto 
                { 
                    Success = false, 
                    ErrorMessage = ex.Message.Replace("'", "").Replace("\"", "'")
                                              .Replace("\r", "\\r").Replace("\n", "\\n")
                };
            }
        }
    }
}
