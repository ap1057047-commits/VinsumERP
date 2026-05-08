using ERP.Domain.Entities.Current;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Data
{
    public partial class ERPContext
    {
        public virtual DbSet<LabourMaster> LabourMasters { get; set; }
    }
}
