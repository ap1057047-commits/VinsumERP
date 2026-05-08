using ERP.Application.Queries;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class GetGLNatureHandler : IRequestHandler<GetGLNatureQuery, List<DropdownOptionDto>>
    {
        private readonly ERPContext _context;

        public GetGLNatureHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<DropdownOptionDto>> Handle(GetGLNatureQuery request, CancellationToken ct)
        {
            var sql = """
            SELECT CAST(ACCOUNT_NATURE AS VARCHAR(10)) AS Value,
                   ACCOUNT_NATURE_DESC AS Label
            FROM FIN_GL_ACCOUNT_NATURE
        """;

            return await _context.Database
                .SqlQueryRaw<DropdownOptionDto>(sql)
                .ToListAsync(ct);
        }
    }
}
