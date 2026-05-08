using ERP.Application.DTOs;

using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

public class GetBookingSlaInitHandler : IRequestHandler<GetBookingSlaInit, BookingSlaInitDto>
{
    private readonly ERPContext _context;

    public GetBookingSlaInitHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<BookingSlaInitDto> Handle(GetBookingSlaInit request, CancellationToken cancellationToken)
    {
        var consignors = await _context.Database
            .SqlQueryRaw<DropdownItemDto>(
                @"SELECT 
                    CAST(CUSTOMER_CODE AS varchar) AS Value,
                    UPPER(CUSTOMER_NAME)+'->'+CAST(CUSTOMER_CODE AS varchar) AS Text
                  FROM CUSTOMER
                  WHERE BRANCH='" + request.Branch + @"'
                  ORDER BY CUSTOMER_NAME")
            .ToListAsync(cancellationToken);

        var bookingBranch = await _context.Database
            .SqlQueryRaw<DropdownItemDto>(
                @"SELECT 
                    CAST(BRANCH_CODE AS varchar) AS Value,
                    BRANCH_CODE+' : '+UPPER(BRANCH_NAME) AS Text
                  FROM Branch_Master
                  WHERE BRANCH_CODE='" + request.Branch + @"'
                  AND ISACTIVE='Y'")
            .ToListAsync(cancellationToken);

        var deliveryBranches = await _context.Database
            .SqlQueryRaw<DropdownItemDto>(
                @"SELECT 
                    CAST(BRANCH_CODE AS varchar) AS Value,
                    BRANCH_CODE+' : '+UPPER(BRANCH_NAME) AS Text
                  FROM Branch_Master
                  WHERE BRANCH_CODE<>'" + request.Branch + @"'
                  AND ISACTIVE='Y'")
            .ToListAsync(cancellationToken);

        var grid = await _context.Database
            .SqlQueryRaw<BookingSlaGridDto>(
                @"SELECT 
                    CAST(CNOR_CODE AS varchar) CNOR_CODE,
                    CNOR_CONTACT_NAME,
                    CNOR_CONTACT_DESG,
                    CNOR_CONTACT_EMAIL,
                    CNOR_CONTACT_MOBILE,
                    BKG_BRANCH,
                    DLY_BRANCH,
                    CAST(CNEE_CODE AS varchar) CNEE_CODE,
                    CNEE_CONTACT_NAME,
                    CNEE_CONTACT_DESG,
                    CNEE_CONTACT_EMAIL,
                    CNEE_CONTACT_MOBILE,
                    CAST(BKG_WEIGHT AS varchar) BKG_WEIGHT,
                    CAST(FTL_TAT_DAYS AS varchar) FTL_TAT_DAYS,
                    CAST(FTL_BIZ_WEIGHT AS varchar) FTL_BIZ_WEIGHT,
                    CAST(PTL_TAT_DAYS AS varchar) PTL_TAT_DAYS,
                    CAST(PTL_BIZ_WEIGHT AS varchar) PTL_BIZ_WEIGHT,
                    CAST(EXPRESS_TAT_DAYS AS varchar) EXPRESS_TAT_DAYS,
                    CAST(EXPRESS_BIZ_WEIGHT AS varchar) EXPRESS_BIZ_WEIGHT,
                    CAST(AIR_TAT_DAYS AS varchar) AIR_TAT_DAYS,
                    CAST(AIR_BIZ_WEIGHT AS varchar) AIR_BIZ_WEIGHT,
                    CAST(TRAIN_TAT_DAYS AS varchar) TRAIN_TAT_DAYS,
                    CAST(TRAIN_BIZ_WEIGHT AS varchar) TRAIN_BIZ_WEIGHT,
                    CAST(WH_STOCK_DAYS AS varchar) WH_STOCK_DAYS,
                    CAST(WH_ARE_REQUIRED AS varchar) WH_ARE_REQUIRED,
                    PAYMENT_MODE_BOD,
                    PAYMENT_MODE_TBB,
                    PAYMENT_MODE_COD,
                    CAST(PAYMENT_DAYS AS varchar) PAYMENT_DAYS,
                    REMARKS
                 FROM CT_BOOKING_SLA
                 WHERE BKG_BRANCH='" + request.Branch + @"'")
            .ToListAsync(cancellationToken);

        return new BookingSlaInitDto
        {
            BookingBranches = bookingBranch,
            Consignors = consignors,
            DeliveryBranches = deliveryBranches,
            Grid = grid
        };
    }
}
