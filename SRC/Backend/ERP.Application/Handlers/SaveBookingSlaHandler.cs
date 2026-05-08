using ERP.Application.Commands;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

public class SaveBookingSlaHandler : IRequestHandler<SaveBookingSla>
{
    private readonly ERPContext _context;

    public SaveBookingSlaHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task Handle(SaveBookingSla request, CancellationToken cancellationToken)
    {
        var d = request.Data;

        var sql = @"
INSERT INTO CT_BOOKING_SLA
(
 CNOR_CODE,CNOR_CONTACT_NAME,CNOR_CONTACT_DESG,CNOR_CONTACT_EMAIL,CNOR_CONTACT_MOBILE,
 BKG_BRANCH,DLY_BRANCH,
 CNEE_CODE,CNEE_CONTACT_NAME,CNEE_CONTACT_DESG,CNEE_CONTACT_EMAIL,CNEE_CONTACT_MOBILE,
 BKG_WEIGHT,
 FTL_TAT_DAYS,FTL_BIZ_WEIGHT,
 PTL_TAT_DAYS,PTL_BIZ_WEIGHT,
 EXPRESS_TAT_DAYS,EXPRESS_BIZ_WEIGHT,
 AIR_TAT_DAYS,AIR_BIZ_WEIGHT,
 TRAIN_TAT_DAYS,TRAIN_BIZ_WEIGHT,
 WH_STOCK_DAYS,WH_ARE_REQUIRED,
 PAYMENT_MODE_BOD,PAYMENT_MODE_TBB,PAYMENT_MODE_COD,
 PAYMENT_DAYS,REMARKS,CREATED_BY,CREATED_ON
)
VALUES
(
 @CNOR_CODE,@CNOR_CONTACT_NAME,@CNOR_CONTACT_DESG,@CNOR_CONTACT_EMAIL,@CNOR_CONTACT_MOBILE,
 @BKG_BRANCH,@DLY_BRANCH,
 @CNEE_CODE,@CNEE_CONTACT_NAME,@CNEE_CONTACT_DESG,@CNEE_CONTACT_EMAIL,@CNEE_CONTACT_MOBILE,
 @BKG_WEIGHT,
 @FTL_TAT_DAYS,@FTL_BIZ_WEIGHT,
 @PTL_TAT_DAYS,@PTL_BIZ_WEIGHT,
 @EXPRESS_TAT_DAYS,@EXPRESS_BIZ_WEIGHT,
 @AIR_TAT_DAYS,@AIR_BIZ_WEIGHT,
 @TRAIN_TAT_DAYS,@TRAIN_BIZ_WEIGHT,
 @WH_STOCK_DAYS,@WH_ARE_REQUIRED,
 @PAYMENT_MODE_BOD,@PAYMENT_MODE_TBB,@PAYMENT_MODE_COD,
 @PAYMENT_DAYS,@REMARKS,@CREATED_BY,GETDATE()
)";

        await _context.Database.ExecuteSqlRawAsync(
            sql,
            new SqlParameter("@CNOR_CODE", d.CNOR_CODE),
            new SqlParameter("@CNOR_CONTACT_NAME", d.CNOR_CONTACT_NAME),
            new SqlParameter("@CNOR_CONTACT_DESG", d.CNOR_CONTACT_DESG),
            new SqlParameter("@CNOR_CONTACT_EMAIL", d.CNOR_CONTACT_EMAIL),
            new SqlParameter("@CNOR_CONTACT_MOBILE", d.CNOR_CONTACT_MOBILE),

            new SqlParameter("@BKG_BRANCH", d.BKG_BRANCH),
            new SqlParameter("@DLY_BRANCH", d.DLY_BRANCH),

            new SqlParameter("@CNEE_CODE", d.CNEE_CODE),
            new SqlParameter("@CNEE_CONTACT_NAME", d.CNEE_CONTACT_NAME),
            new SqlParameter("@CNEE_CONTACT_DESG", d.CNEE_CONTACT_DESG),
            new SqlParameter("@CNEE_CONTACT_EMAIL", d.CNEE_CONTACT_EMAIL),
            new SqlParameter("@CNEE_CONTACT_MOBILE", d.CNEE_CONTACT_MOBILE),

            new SqlParameter("@BKG_WEIGHT", d.BKG_WEIGHT),

            new SqlParameter("@FTL_TAT_DAYS", d.FTL_TAT_DAYS),
            new SqlParameter("@FTL_BIZ_WEIGHT", d.FTL_BIZ_WEIGHT),

            new SqlParameter("@PTL_TAT_DAYS", d.PTL_TAT_DAYS),
            new SqlParameter("@PTL_BIZ_WEIGHT", d.PTL_BIZ_WEIGHT),

            new SqlParameter("@EXPRESS_TAT_DAYS", d.EXPRESS_TAT_DAYS),
            new SqlParameter("@EXPRESS_BIZ_WEIGHT", d.EXPRESS_BIZ_WEIGHT),

            new SqlParameter("@AIR_TAT_DAYS", d.AIR_TAT_DAYS),
            new SqlParameter("@AIR_BIZ_WEIGHT", d.AIR_BIZ_WEIGHT),

            new SqlParameter("@TRAIN_TAT_DAYS", d.TRAIN_TAT_DAYS),
            new SqlParameter("@TRAIN_BIZ_WEIGHT", d.TRAIN_BIZ_WEIGHT),

            new SqlParameter("@WH_STOCK_DAYS", d.WH_STOCK_DAYS),
            new SqlParameter("@WH_ARE_REQUIRED", d.WH_ARE_REQUIRED),

            new SqlParameter("@PAYMENT_MODE_BOD", d.PAYMENT_MODE_BOD ? "Y" : "N"),
            new SqlParameter("@PAYMENT_MODE_TBB", d.PAYMENT_MODE_TBB ? "Y" : "N"),
            new SqlParameter("@PAYMENT_MODE_COD", d.PAYMENT_MODE_COD ? "Y" : "N"),

            new SqlParameter("@PAYMENT_DAYS", d.PAYMENT_DAYS),
            new SqlParameter("@REMARKS", d.REMARKS),
            new SqlParameter("@CREATED_BY", d.CREATED_BY)
        , cancellationToken);
    }
}
