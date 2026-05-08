using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;

namespace ERP.Application.Handlers
{
    public class GetHolidayEventsQuery : IRequest<List<HolidayEventDto>>
    {
        public int DivCode { get; set; }
    }

    public class GetHolidayEventsQueryHandler : IRequestHandler<GetHolidayEventsQuery, List<HolidayEventDto>>
    {
        private readonly OracleDbContext _context;

        public GetHolidayEventsQueryHandler(OracleDbContext context)
        {
            _context = context;
        }

        public async Task<List<HolidayEventDto>> Handle(GetHolidayEventsQuery request, CancellationToken cancellationToken)
        {
            string sql = @"SELECT 
                            HOLIDAY_NAME AS HolidayName, 
                            EVENT_DATE AS EventDate, 
                            E_COLOR AS EColor, 
                            ZONE_CODE AS ZoneCode,
                            DIV_CODE AS DivCode,
                            HOLIDAY_TYPE AS HolidayType,
                            PERIOD_FROM AS PeriodFrom,
                            PERIOD_TO AS PeriodTo,
                            EFFECTIVE_STATUS AS EffectiveStatus,
                            AUD_USER AS AudUser,
                            AUD_DATE AS AudDate
                           FROM HRM_HOLIDAY 
                           WHERE DIV_CODE = {0} AND EFFECTIVE_STATUS = 'Y'";

            var rawHolidays = await _context.Database.SqlQueryRaw<HolidayMasterDto>(sql, request.DivCode)
                .ToListAsync(cancellationToken);

            var eventsList = rawHolidays.Select(h => new HolidayEventDto
            {
                Title = h.HolidayName,
                Start = h.EventDate.ToString("yyyy-MM-dd"),
                BackgroundColor = !string.IsNullOrEmpty(h.EColor) ? h.EColor : "rgb(40, 167, 69)",
                ZoneCode = h.ZoneCode
            }).ToList();

            var distinctEventsList = eventsList
                .GroupBy(e => new { e.Title, e.Start, e.BackgroundColor })
                .Select(group => group.First())
                .ToList();

            return distinctEventsList;
        }
    }
}
