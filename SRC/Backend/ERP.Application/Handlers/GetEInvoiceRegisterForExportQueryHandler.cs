using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using System.Data;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class GetEInvoiceRegisterForExportQueryHandler
    {
        private readonly ERPContext _context;

        public GetEInvoiceRegisterForExportQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<ApiResponseDto<DataTable>> Handle(GetEInvoiceRegisterForExportQuery query)
        {
            try
            {
                // Validations
                if (query.FromDate == DateTime.MinValue)
                {
                    return new ApiResponseDto<DataTable>
                    {
                        Success = false,
                        Message = "Validation: Please select From Date!"
                    };
                }

                if (query.ToDate == DateTime.MinValue)
                {
                    return new ApiResponseDto<DataTable>
                    {
                        Success = false,
                        Message = "Validation: Please select To Date!"
                    };
                }

                var dataTable = new DataTable();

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
                    command.CommandType = CommandType.Text;
                    command.Parameters.Add(new SqlParameter("@FromDate", query.FromDate.Date));
                    command.Parameters.Add(new SqlParameter("@ToDate", query.ToDate.Date));

                    await _context.Database.OpenConnectionAsync();

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        dataTable.Load(reader);
                    }

                    await _context.Database.CloseConnectionAsync();
                }

                return new ApiResponseDto<DataTable>
                {
                    Success = true,
                    Data = dataTable,
                    Message = "Data retrieved successfully for export."
                };
            }
            catch (Exception ex)
            {
                return new ApiResponseDto<DataTable>
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }
    }
}