using Microsoft.EntityFrameworkCore;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.Application.Handlers
{
    public class GetLabourListQueryHandler
    {
        private readonly OracleDbContext _context;

        public GetLabourListQueryHandler(OracleDbContext context)
        {
            _context = context;
        }

        public async Task<List<HrmLabourMastDto>> Handle(GetLabourListQuery query)
        {
            // Simple SELECT * is safer after reverting types to string/int
            var entities = await _context.HRM_LABOUR_MAST
                .FromSqlRaw("SELECT * FROM HRMSTEST.HRM_LABOUR_MAST WHERE LABOUR_ID IS NOT NULL")
                .AsNoTracking()
                .OrderByDescending(x => x.LABOUR_ID)
                .Take(500)
                .ToListAsync();

            // Map to DTO in memory
            var data = entities.Select(x => new HrmLabourMastDto
                {
                    LabourId = x.LABOUR_ID,
                    DivCode = x.DIV_CODE,
                    BranchCode = x.BRANCH_CODE,
                    VendorCode = x.VENDOR_CODE,
                    LCode = x.L_CODE,
                    FirstName = x.FIRST_NAME,
                    LastName = x.LAST_NAME,
                    Doj = x.DOJ,
                    LabourType = x.LABOUR_TYPE,
                    Uom = x.UOM,
                    Longitude = x.LONGITUDE,
                    Latitude = x.LATITUDE,
                    Address = x.ADDRESS,
                    PanNo = x.PAN_NO,
                    AdhaarNo = x.ADHAAR_NO,
                    MobileNo = x.MOBILE_NO,
                    ActiveStatus = x.ACTIVE_STATUS,
                    LocVarified = x.LOC_VARIFIED,
                    PicVarified = x.PIC_VARIFIED,
                    SelfPunchFlag = x.SELF_PUNCH_FLAG,
                    SupervisorId = x.SUPERVISOR_ID,
                    ShiftFrom = x.SHIFT_FROM,
                    ShiftTo = x.SHIFT_TO,
                    LAmount = x.L_AMOUNT,
                    BankBranch = x.BANK_BRANCH,
                    BankName = x.BANK_NAME,
                    IfscCode = x.IFSC_CODE,
                    AccountNo = x.ACCOUNT_NO,
                    BiomaxCode = x.BIOMAX_CODE,
                    ImgPath = x.IMG_PATH,
                    UserFcmToken = x.USER_FCM_TOKEN,
                    Dol = x.DOL,
                    ZoneSupervisor = x.ZONE_SUPERVISOR,
                    Cosine = x.COSINE,
                    RequestedImg = x.REQUESTED_IMG,
                    EmplId = x.EMPLID,
                    AadhaarImg = x.AADHAAR_IMG
                })
                .ToList();

            return data;
        }
    }
}
