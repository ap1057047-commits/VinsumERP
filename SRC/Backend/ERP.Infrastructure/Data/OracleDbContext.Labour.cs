using ERP.Domain.Entities;
using ERP.Domain.Entities.Current;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Data
{
    public partial class OracleDbContext
    {
        public DbSet<HrmLabourMast> HRM_LABOUR_MAST { get; set; }
    }
}
