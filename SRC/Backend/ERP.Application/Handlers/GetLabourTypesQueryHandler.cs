using Microsoft.EntityFrameworkCore;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.Application.Handlers
{
    public class GetLabourTypesQueryHandler
    {
        private readonly OracleDbContext _context;

        public GetLabourTypesQueryHandler(OracleDbContext context)
        {
            _context = context;
        }

        public async Task<List<string>> Handle()
        {
            // Fetch distinct labour types
            // Since we need just strings, we can use Select
            var data = await _context.HRM_LABOUR_MAST
                .Select(x => x.LABOUR_TYPE)
                .Distinct()
                .Where(x => !string.IsNullOrEmpty(x) && x != "NA")
                .ToListAsync();

            return data;
        }
    }
}
