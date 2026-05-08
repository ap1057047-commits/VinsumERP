using Azure.Core;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Handlers
{
    public class UserConveyanceReportHandler : IRequestHandler<GetUserConveyanceReportEportQuery, HandlerResult<DataTable>>
        {
        private readonly ERPContext _context;

        public UserConveyanceReportHandler(ERPContext context)
        {
            _context = context;
        }

        //public async Task<HandlerResult<object>> Handle(GetUserConveyanceReportEportQuery request, CancellationToken cancellationToken)
        //{

        //    try
        //    {
        //        var sql = GetQuery("", request.request.FromDate.ToString(), request.request.ToDate.ToString());
                                

        //        var data = await _context.Database
        //            .SqlQueryRaw<object>(sql)
        //            .ToListAsync(cancellationToken);

        //        if (data != null)
        //        {
        //            return HandlerResult<object>.SuccessResult(data);
        //        }
        //        else
        //        {
        //            return HandlerResult<object>.Failure("Record not found");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        // Catch unexpected errors             
        //        return HandlerResult<object>.Failure("Handler Expection : " + ex.Message);
        //    }
        //}

        public string GetQuery(string empId,string fromDate, string toDate)
        {
           string str = @"select a.request_no,a.ENTRY_DATE,a.emplid,b.UserName,FORMAT(a.VISIT_FROM_DATE,'dd-MMM-yyyy')VISIT_FROM_DATE,format (a.VISIT_TO_DATE, 'dd-MMM-yyyy')VISIT_TO_DATE,a.VISIT_LOCATION,
              (select h.username from employeemaster h where h.EMPLID=a.manager_code) Manager,
              a.first_approval_status,a.FIRST_APPROVAL_DATE ,a.second_approval_status,a.second_approval_date,
              (select h.username from employeemaster h where h.EMPLID=a.FIRST_APPROVAL_BY) First_Approver,
              a.FIRST_APPROVAL_REMARKS ,
              (select i.username from employeemaster i where i.EMPLID=a.SECOND_APPROVAL_BY) Second_Approver,
              SECOND_APPROVAL_REMARKS, a.MANAGER_MAIL_ID,a.Status,a.PAYMENT_DATE,
              (select i.username from employeemaster i where i.EMPLID=a.PAYMENT_BY) Payment_by,
              (select sum(g.amount) from CONVENIENCE_REQUEST_DETAIL g  where g.REQUEST_NO=a.REQUEST_NO) Amount,
              (select sum(g.APPROVED_AMT) from CONVENIENCE_REQUEST_DETAIL g  where g.REQUEST_NO=a.REQUEST_NO) Approved_Amt
              from CONVENIENCE_REQUEST_HEADER a, EmployeeMaster b  where a.emplid=b.EMPLID
              and a.EMPLID='" + empId + @"' and a.REQUEST_DATE between '" + fromDate + @"' AND '" + toDate + @"' order by ENTRY_DATE";
            return str;

        }

        public async Task<HandlerResult<DataTable>> Handle(GetUserConveyanceReportEportQuery query, CancellationToken cancellationToken)
        {
            try
            {
                var dt = new DataTable();

                var sql = GetQuery(query.request.empId, query.request.FromDate.ToString(), query.request.ToDate.ToString());

                var connection = _context.Database.GetDbConnection();

                if (connection.State != ConnectionState.Open)
                {
                    await connection.OpenAsync(cancellationToken);
                }

                using var command = connection.CreateCommand();
                command.CommandText = sql;              

                using var reader = await command.ExecuteReaderAsync(cancellationToken);
                dt.Load(reader);

                return HandlerResult<DataTable>.SuccessResult(dt);
            }
            catch (Exception ex)
            {
                return HandlerResult<DataTable>.Failure(ex.Message);
            }
        }

    }
}
