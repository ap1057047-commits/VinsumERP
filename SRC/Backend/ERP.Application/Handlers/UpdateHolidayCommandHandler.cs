using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ERP.Application.Handlers
{
    public class UpdateHolidayCommand : IRequest<bool>
    {
        public UpdateHolidayDto Data { get; set; }
    }

    public class UpdateHolidayCommandHandler : IRequestHandler<UpdateHolidayCommand, bool>
    {
        private readonly OracleDbContext _context;

        public UpdateHolidayCommandHandler(OracleDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(UpdateHolidayCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var data = request.Data;
                string newName = data.NewHolidayName.ToUpper();
                string newDtStr = data.NewEventDate.ToString("dd-MMM-yyyy");
                string oldName = data.OldHolidayName.ToUpper();
                string oldDtStr = data.OldEventDate.ToString("dd-MMM-yyyy");
                string newColor = data.NewColor;
                string audUser = data.User;
                int divCode = data.DivCode;

                string updateSql = @"UPDATE HRM_HOLIDAY 
                                     SET HOLIDAY_NAME = {0}, 
                                         EVENT_DATE = TO_DATE({1}, 'DD-MON-YYYY'),
                                         PERIOD_FROM = TO_DATE({1}, 'DD-MON-YYYY'),
                                         PERIOD_TO = TO_DATE({1}, 'DD-MON-YYYY'),
                                         E_COLOR = {2},
                                         LAST_UPD_USER = {3},
                                         LAST_UPD_DATE = SYSDATE
                                     WHERE HOLIDAY_NAME = {4} 
                                     AND TRUNC(EVENT_DATE) = TO_DATE({5}, 'DD-MON-YYYY')
                                     AND DIV_CODE = {6}";

                await _context.Database.ExecuteSqlRawAsync(updateSql, 
                    newName, newDtStr, newColor, audUser, oldName, oldDtStr, divCode);

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating holiday: " + ex.Message);
            }
        }
    }
}
