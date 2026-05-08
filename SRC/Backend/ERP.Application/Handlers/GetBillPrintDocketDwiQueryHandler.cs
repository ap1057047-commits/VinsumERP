using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

public class GetBillPrintDocketDwiQueryHandler
    : IRequestHandler<GetBillPrintDocketDwiQuery, List<BillPrintDocketDwiDto>>
{
    private readonly classTransConnection _tran;

    public GetBillPrintDocketDwiQueryHandler(IConfiguration configuration)
    {
        _tran = new classTransConnection(configuration);
    }

    public Task<List<BillPrintDocketDwiDto>> Handle(
        GetBillPrintDocketDwiQuery request,
        CancellationToken cancellationToken)
    {
        List<BillPrintDocketDwiDto> result = new();

        _tran.TransactionBegin();

        SqlDataReader sdr = _tran.getDataReaderTrans(
            @"select bd.DWBNO as 'Docket No.',
                     (SELECT did.INVOICENO + ', '
                      FROM dwbitemdetails DID
                      where DID.dwbno=dd.dwbno
                      FOR XML PATH('')) as 'Invoice No',
                     convert(VARCHAR(8), dd.DWB_DATE, 3) as 'Book Date',
                     dd.Origin as 'From',
                     dd.Destination as 'To',
                     upper(dd.PRODUCT_CODE) as Mode,
                     dd.CHARGABLE_WEIGHT as 'Weight',
                     isnull(dd.rate,
                       CASE WHEN dd.CHARGABLE_WEIGHT!=0
                            THEN (cast(round(Freight/dd.CHARGABLE_WEIGHT,2) as decimal(18,2)))
                            ELSE 0 END) AS 'Rate',
                     ISNULL(Freight,0) Freight,
                     ISNULL(FOV,0) ROV,
                     ISNULL(FOD,0) 'FOD/COD',
                     ISNULL([Ess Chg],0) as 'Fuel Ch.',
                     ISNULL(Collection,0) as 'Coll. Ch.',
                     ISNULL(Delivery,0) as 'Del. Ch.',
                     ISNULL(Hamali,0) Hamali,
                     ISNULL(DWB,0) as 'Dkt. Ch.',
                     ISNULL(Misc,0) as 'Misc Ch.',
                     ISNULL(Other,0) as 'W/H Ch.',
                     ISNULL(Freight,0) + ISNULL(DWB,0) + ISNULL(FOV,0) +
                     ISNULL(FOD,0) + ISNULL(Collection,0) + ISNULL(Hamali,0) +
                     ISNULL(Delivery,0) + ISNULL(Misc,0) +
                     ISNULL([Ess Chg],0) + ISNULL(Other,0) as ' Sub Total'
              from BillDetail bd
              join DWB_DATA dd on(bd.dwbno=dd.dwbno)
              join (
                    SELECT DWBNO, Freight, DWB, Fov, Fod, Collection,
                           Hamali, Delivery, Misc, [Ess Chg], Other
                    FROM (
                          SELECT DWBNO, ChargeType, ChargeAmount
                          FROM DWBChargesDetails
                         ) AS SourceTable
                    PIVOT (
                          sum(ChargeAmount)
                          FOR ChargeType IN
                          (Freight, DWB, Fov, Fod, Collection,
                           Hamali, Delivery, Misc, [Ess Chg], Other)
                    ) AS PivotTable
              ) fd on(bd.DWBNO=fd.Dwbno)
              where GROUPINVNUMBER='" + request.GroupInvNumber + @"'
              order by dd.DWB_DATE, bd.DWBNO");

        while (sdr.Read())
        {
            result.Add(new BillPrintDocketDwiDto
            {
                Docket_No_ = sdr["Docket No."].ToString(),
                Invoice_No = sdr["Invoice No"].ToString(),
                Book_Date = sdr["Book Date"].ToString(),
                From = sdr["From"].ToString(),
                To = sdr["To"].ToString(),
                Mode = sdr["Mode"].ToString(),
                Weight = decimal.Parse(sdr["Weight"].ToString()),
                Rate = decimal.Parse(sdr["Rate"].ToString()),
                Freight = decimal.Parse(sdr["Freight"].ToString()),
                ROV = decimal.Parse(sdr["ROV"].ToString()),
                FOD_COD = decimal.Parse(sdr["FOD/COD"].ToString()),
                Fuel_Ch_ = decimal.Parse(sdr["Fuel Ch."].ToString()),
                Coll_Ch_ = decimal.Parse(sdr["Coll. Ch."].ToString()),
                Del_Ch_ = decimal.Parse(sdr["Del. Ch."].ToString()),
                Hamali = decimal.Parse(sdr["Hamali"].ToString()),
                Dkt_Ch_ = decimal.Parse(sdr["Dkt. Ch."].ToString()),
                Misc_Ch_ = decimal.Parse(sdr["Misc Ch."].ToString()),
                W_H_Ch_ = decimal.Parse(sdr["W/H Ch."].ToString()),
                Sub_Total = decimal.Parse(sdr[" Sub Total"].ToString())
            });
        }

        sdr.Close();
        _tran.Transaction_Commit();
        _tran.ConnectionClose();

        return Task.FromResult(result);
    }
}
