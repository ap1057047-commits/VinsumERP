using ERP.Domain.Entities;
using ERP.Domain.Entities.Current;
using ERP.Infrastructure.QueryModels;
using Microsoft.EntityFrameworkCore;
using Oracle.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace ERP.Infrastructure.Data
{
    public partial class OracleDbContext : DbContext
    {
        public OracleDbContext(DbContextOptions<OracleDbContext> options)
            : base(options)
        {
        }

        public DbSet<HRM_EMPLOYEE_MAST> HRM_EMPLOYEE_MAST { get; set; }
        public DbSet<CM_ERP_MESSAGE> CM_ERP_MESSAGE { get; set; }
        public DbSet<FAM_AC_YEAR_MAST> FAM_AC_YEAR_MAST { get; set; }
        public DbSet<CM_BRANCH> CM_BRANCH { get; set; }
        public DbSet<CM_MENU_MASTER> CM_MENU_MASTER { get; set; }
        public DbSet<CM_MENU_ROLE> CM_MENU_ROLE { get; set; }
        public DbSet<HRT_EXPERIENCE_MAST> HRT_EXPERIENCE_MAST { get; set; }
        public DbSet<HRT_FAMILY_DTL> HRT_FAMILY_DTL { get; set; }
        public DbSet<HRM_DOCUMENT_MAST> HRM_DOCUMENT_MAST { get; set; }
        public DbSet<CtItAsset> CT_IT_ASSET { get; set; }
        public DbSet<CmItAssetMast> CM_IT_ASSET_MAST { get; set; }
        public DbSet<HrtResignMast> HRT_RESIGN_MAST { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<HRM_EMPLOYEE_MAST>().HasNoKey();
            modelBuilder.Entity<CM_ERP_MESSAGE>().HasNoKey();
            modelBuilder.Entity<FAM_AC_YEAR_MAST>().HasNoKey();
            modelBuilder.Entity<CM_BRANCH>().HasNoKey();
            modelBuilder.Entity<CM_MENU_MASTER>().HasNoKey();
            modelBuilder.Entity<CM_MENU_ROLE>().HasNoKey();
            modelBuilder.Entity<HRT_EXPERIENCE_MAST>().HasNoKey();
            modelBuilder.Entity<HRT_FAMILY_DTL>().HasNoKey();
            modelBuilder.Entity<HRM_DOCUMENT_MAST>().HasNoKey();
            modelBuilder.Entity<CtItAsset>().HasKey(e => new { e.DivCode, e.AssetCode, e.SerialNo });
            modelBuilder.Entity<CmItAssetMast>().HasKey(e => new { e.DivCode, e.AssetCode });
            modelBuilder.Entity<HrtResignMast>().HasKey(e => new { e.DivCode, e.EmplId });
            modelBuilder.Entity<HrmLabourMast>().HasNoKey();

            modelBuilder.Entity<DropDownQueryModel>()
               .HasNoKey()
               .ToView(null);


        }
    }
}