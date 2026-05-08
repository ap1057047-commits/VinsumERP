using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

public class GetBookingSlaGridHandler : IRequestHandler<GetBookingSlaGrid, List<BookingSlaGridDto>>
{
    private readonly ERPContext _context;

    public GetBookingSlaGridHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<List<BookingSlaGridDto>> Handle(GetBookingSlaGrid request, CancellationToken cancellationToken)
    {
        var result = new List<BookingSlaGridDto>();

        using var conn = _context.Database.GetDbConnection();
        using var cmd = conn.CreateCommand();

        cmd.CommandText = @"
            SELECT
                CNOR_CODE,
                CNOR_CONTACT_NAME,
                CNOR_CONTACT_DESG,
                CNOR_CONTACT_EMAIL,
                CNOR_CONTACT_MOBILE,
                BKG_BRANCH,
                DLY_BRANCH,
                CNEE_CODE,
                CNEE_CONTACT_NAME,
                CNEE_CONTACT_DESG,
                CNEE_CONTACT_EMAIL,
                CNEE_CONTACT_MOBILE,
                BKG_WEIGHT,
                FTL_TAT_DAYS,
                FTL_BIZ_WEIGHT,
                PTL_TAT_DAYS,
                PTL_BIZ_WEIGHT,
                EXPRESS_TAT_DAYS,
                EXPRESS_BIZ_WEIGHT,
                AIR_TAT_DAYS,
                AIR_BIZ_WEIGHT,
                TRAIN_TAT_DAYS,
                TRAIN_BIZ_WEIGHT,
                WH_STOCK_DAYS,
                WH_ARE_REQUIRED,
                PAYMENT_MODE_BOD,
                PAYMENT_MODE_TBB,
                PAYMENT_MODE_COD,
                PAYMENT_DAYS,
                REMARKS
            FROM CT_BOOKING_SLA
            WHERE BKG_BRANCH = @Branch";

        var p = cmd.CreateParameter();
        p.ParameterName = "@Branch";
        p.Value = request.Branch;
        cmd.Parameters.Add(p);

        if (conn.State != ConnectionState.Open)
            await conn.OpenAsync(cancellationToken);

        using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            result.Add(new BookingSlaGridDto
            {
                CNOR_CODE = Convert.ToString(reader.GetValue(0)),
                CNOR_CONTACT_NAME = Convert.ToString(reader.GetValue(1)),
                CNOR_CONTACT_DESG = Convert.ToString(reader.GetValue(2)),
                CNOR_CONTACT_EMAIL = Convert.ToString(reader.GetValue(3)),
                CNOR_CONTACT_MOBILE = Convert.ToString(reader.GetValue(4)),
                BKG_BRANCH = Convert.ToString(reader.GetValue(5)),
                DLY_BRANCH = Convert.ToString(reader.GetValue(6)),
                CNEE_CODE = Convert.ToString(reader.GetValue(7)),
                CNEE_CONTACT_NAME = Convert.ToString(reader.GetValue(8)),
                CNEE_CONTACT_DESG = Convert.ToString(reader.GetValue(9)),
                CNEE_CONTACT_EMAIL = Convert.ToString(reader.GetValue(10)),
                CNEE_CONTACT_MOBILE = Convert.ToString(reader.GetValue(11)),

                BKG_WEIGHT = Convert.ToDecimal(reader.GetValue(12)),
                FTL_TAT_DAYS = Convert.ToInt32(reader.GetValue(13)),
                FTL_BIZ_WEIGHT = Convert.ToDecimal(reader.GetValue(14)),
                PTL_TAT_DAYS = Convert.ToInt32(reader.GetValue(15)),
                PTL_BIZ_WEIGHT = Convert.ToDecimal(reader.GetValue(16)),
                EXPRESS_TAT_DAYS = Convert.ToInt32(reader.GetValue(17)),
                EXPRESS_BIZ_WEIGHT = Convert.ToDecimal(reader.GetValue(18)),
                AIR_TAT_DAYS = Convert.ToInt32(reader.GetValue(19)),
                AIR_BIZ_WEIGHT = Convert.ToDecimal(reader.GetValue(20)),
                TRAIN_TAT_DAYS = Convert.ToInt32(reader.GetValue(21)),
                TRAIN_BIZ_WEIGHT = Convert.ToDecimal(reader.GetValue(22)),
                WH_STOCK_DAYS = Convert.ToInt32(reader.GetValue(23)),
                WH_ARE_REQUIRED = Convert.ToDecimal(reader.GetValue(24)),

                PAYMENT_MODE_BOD = Convert.ToString(reader.GetValue(25)),
                PAYMENT_MODE_TBB = Convert.ToString(reader.GetValue(26)),
                PAYMENT_MODE_COD = Convert.ToString(reader.GetValue(27)),
                PAYMENT_DAYS = Convert.ToInt32(reader.GetValue(28)),
                REMARKS = Convert.ToString(reader.GetValue(29))
            });
        }

        return result;
    }
}
