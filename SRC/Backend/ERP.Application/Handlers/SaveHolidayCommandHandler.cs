using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;

namespace ERP.Application.Handlers
{
    public class SaveHolidayCommand : IRequest<string>
    {
        public SaveHolidayMasterDto Data { get; set; }
    }

    public class SaveHolidayCommandHandler : IRequestHandler<SaveHolidayCommand, string>
    {
        private readonly OracleDbContext _context;

        public SaveHolidayCommandHandler(OracleDbContext context)
        {
            _context = context;
        }

        public async Task<string> Handle(SaveHolidayCommand request, CancellationToken cancellationToken)
        {
            try
            {
                string evtName = request.Data.HolidayName.ToUpper();
                string evtDt = request.Data.EventDate.ToString("dd-MMM-yyyy"); 
                string eColor = request.Data.Color;
                string audUser = request.Data.User;
                int divCode = request.Data.DivCode;

                if (request.Data.BranchCode == "ALL")
                {
                    string branchSql = "SELECT DISTINCT BRANCH_CODE FROM CM_BRANCH WHERE DIV_CODE = {0} AND BRANCH_CODE = ACTR_CODE";
                    var branches = await _context.Database.SqlQueryRaw<string>(branchSql, divCode).ToListAsync(cancellationToken);

                    foreach (var branch in branches)
                    {
                        string insertSql = @"INSERT INTO HRM_HOLIDAY (DIV_CODE, HOLIDAY_TYPE, HOLIDAY_NAME, EVENT_DATE, PERIOD_FROM, PERIOD_TO, ZONE_CODE, EFFECTIVE_STATUS, E_COLOR, AUD_USER, AUD_DATE)
                                             VALUES ({0}, {1}, {2}, TO_DATE({3}, 'DD-MON-YYYY'), TO_DATE({4}, 'DD-MON-YYYY'), TO_DATE({5}, 'DD-MON-YYYY'), {6}, 'Y', {7}, {8}, SYSDATE)";
                        
                        await _context.Database.ExecuteSqlRawAsync(insertSql, divCode, evtName, evtName, evtDt, evtDt, evtDt, branch, eColor, audUser);
                    }
                }
                else
                {
                    string branchCode = request.Data.BranchCode;
                    if (branchCode.Contains("-"))
                    {
                        branchCode = branchCode.Split('-')[0];
                    }

                    string insertSql = @"INSERT INTO HRM_HOLIDAY (DIV_CODE, HOLIDAY_TYPE, HOLIDAY_NAME, EVENT_DATE, PERIOD_FROM, PERIOD_TO, ZONE_CODE, EFFECTIVE_STATUS, E_COLOR, AUD_USER, AUD_DATE)
                                         VALUES ({0}, {1}, {2}, TO_DATE({3}, 'DD-MON-YYYY'), TO_DATE({4}, 'DD-MON-YYYY'), TO_DATE({5}, 'DD-MON-YYYY'), {6}, 'Y', {7}, {8}, SYSDATE)";

                    await _context.Database.ExecuteSqlRawAsync(insertSql, divCode, evtName, evtName, evtDt, evtDt, evtDt, branchCode, eColor, audUser);
                }

                return "Holiday Added Successfully !";
            }
            catch (Exception ex)
            {
                throw new Exception("Error saving holiday: " + ex.Message);
            }
        }
    }
}
