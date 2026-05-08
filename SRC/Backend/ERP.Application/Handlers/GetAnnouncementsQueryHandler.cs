using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class GetAnnouncementsQueryHandler : IRequestHandler<GetAnnouncementsQuery, List<HRMSAnnouncementDto>>
    {
        private readonly ERPContext _context;

        public GetAnnouncementsQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<HRMSAnnouncementDto>> Handle(
            GetAnnouncementsQuery request,
            CancellationToken cancellationToken)
        {
            var sql = """
            SELECT 
                SrNo,
                PolicyName,
                PolicyLink
            FROM HrAnnouncement
            WHERE ISNULL(IsActive,'N') = 'Y'
            ORDER BY SrNo
        """;

            var result = await _context.Database
                .SqlQueryRaw<HRMSAnnouncementDto>(sql)
                .ToListAsync(cancellationToken);

            return result;
        }
    }
}
