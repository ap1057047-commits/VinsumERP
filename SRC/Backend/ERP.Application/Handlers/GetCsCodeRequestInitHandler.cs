using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class GetCsCodeRequestInitHandler : IRequestHandler<GetCsCodeRequestInitQuery, CsCodeRequestInitDto>
    {
        private readonly ERPContext _db;

        public GetCsCodeRequestInitHandler(ERPContext db)
        {
            _db = db;
        }

        public async Task<CsCodeRequestInitDto> Handle(
    GetCsCodeRequestInitQuery r,
    CancellationToken ct)
        {
            var result = new CsCodeRequestInitDto
            {
                RequestDate = DateTime.Now.ToString("yyyy-MM-dd"),
                RequestBranch = r.UserBranch
            };

            // Branches
            result.Branches = await _db.Database
                .SqlQueryRaw<CsCodeBranch>(
                    @"SELECT BRANCH_CODE AS Code,
                     BRANCH_NAME AS Name
              FROM BRANCH_MASTER
              WHERE ISACTIVE='Y'
              ORDER BY BRANCH_CODE")
                .ToListAsync(ct);

            // States
            result.States = await _db.Database
                .SqlQueryRaw<StateDto>(
                    @"SELECT StateCode + '>' + StateNo AS StateCode,
                     StateName
              FROM StateMaster
              WHERE IsActive='Y'
                AND CountryCode='IND'
              ORDER BY StateName")
                .ToListAsync(ct);

            return result;
        }
    }
}
