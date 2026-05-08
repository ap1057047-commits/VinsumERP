using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.Extensions.Configuration;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class GetBillPrintTmMlkLineItemsQueryHandler
        : IRequestHandler<GetBillPrintTmMlkLineItemsQuery, List<BillPrintTmMlkLineItemDto>>
    {
        private readonly classTransConnection _tran;

        public GetBillPrintTmMlkLineItemsQueryHandler(IConfiguration configuration)
        {
            _tran = new classTransConnection(configuration);
        }

        public Task<List<BillPrintTmMlkLineItemDto>> Handle(
            GetBillPrintTmMlkLineItemsQuery request,
            CancellationToken cancellationToken)
        {
            var result = new List<BillPrintTmMlkLineItemDto>();

            string sql = @"
SELECT
    DD.DWBNO AS LR_NO,
    CONVERT(varchar, DD.DWB_DATE, 106) AS [DATE],
    CAST(DD.TOTAL_PCS AS varchar) AS [BOX],
    BMO.BRANCH_NAME AS [FROM],
    BMD.BRANCH_NAME AS [DESTINATION],
    'Milkrun vehicle bill month of ' + FORMAT(DD.DWB_DATE, 'MMM-yyyy') AS DESCP,
    ISNULL(MV.vehicle_no,'MH12QG5001') AS [VEHICLE],
    DD.ServiceMode AS [VEHICLE_TYPE],
    CAST(
        ISNULL(
            DD.rate,
            CAST(ROUND(Freight / DD.CHARGABLE_WEIGHT, 2) AS DECIMAL(18,2))
        ) AS varchar
    ) AS Rate,
    CAST(
        (SELECT C.ChargeAmount FROM DWBChargesDetails C 
         WHERE C.Dwbno = DD.DWBNO AND C.ChargeID = 1111) AS varchar
    ) AS FREIGHT,
    CAST(
        (SELECT C.ChargeAmount FROM DWBChargesDetails C 
         WHERE C.Dwbno = DD.DWBNO AND C.ChargeID = 2222) AS varchar
    ) AS DWB_CHG,
    CAST(
        (SELECT C.ChargeAmount FROM DWBChargesDetails C 
         WHERE C.Dwbno = DD.DWBNO AND C.ChargeID = 5555) AS varchar
    ) AS COLL_PT_HAL,
    CAST(
        (SELECT C.ChargeAmount FROM DWBChargesDetails C 
         WHERE C.Dwbno = DD.DWBNO AND C.ChargeID = 7777) AS varchar
    ) AS DELI_PT_HAL,
    CAST(ISNULL(DD.TOTAL_CHARGE,0) AS varchar) AS TOTAL
FROM DWB_DATA DD
JOIN Branch_Master BMO ON BMO.Branch_Code = DD.ORIGIN
JOIN Branch_Master BMD ON BMD.Branch_Code = DD.DESTINATION
JOIN BILLDETAIL BD ON BD.DWBNO = DD.DWBNO
JOIN BillHeader BH ON BH.GroupInvNumber = BD.GroupInvNumber
LEFT JOIN MilkrunBillWiseVehicle_no MV ON MV.Bill_no = BH.GroupInvNumber
JOIN (
    SELECT DWBNO, Freight, DWB, Fov, Fod, Collection, Hamali, Delivery, Misc, [Ess Chg], [WH Chg], [AWB Chg]
    FROM (
        SELECT DWBNO, ChargeType, ChargeAmount
        FROM DWBChargesDetails
    ) AS SourceTable
    PIVOT (
        SUM(ChargeAmount)
        FOR ChargeType IN (
            Freight, DWB, Fov, Fod, Collection, Hamali, Delivery,
            Misc, [Ess Chg], [WH Chg], [AWB Chg]
        )
    ) AS PivotTable
) fd ON BD.DWBNO = fd.DWBNO
WHERE BD.GROUPINVNUMBER = '" + request.BillNo + @"'
ORDER BY DD.DWB_DATE, BD.DWBNO";


            _tran.TransactionBegin();

            var dr = _tran.getDataReaderTrans(sql);

            while (dr.Read())
            {
                result.Add(new BillPrintTmMlkLineItemDto
                {
                    LR_NO = dr["LR_NO"].ToString(),
                    DATE = dr["DATE"].ToString(),
                    BOX = dr["BOX"].ToString(),
                    FROM = dr["FROM"].ToString(),
                    DESTINATION = dr["DESTINATION"].ToString(),
                    DESCP = dr["DESCP"].ToString(),
                    VEHICLE = dr["VEHICLE"].ToString(),
                    VEHICLE_TYPE = dr["VEHICLE_TYPE"].ToString(),
                    RATE = dr["Rate"].ToString(),
                    FREIGHT = dr["FREIGHT"].ToString(),
                    DWB_CHG = dr["DWB_CHG"].ToString(),
                    COLL_PT_HAL = dr["COLL_PT_HAL"].ToString(),
                    DELI_PT_HAL = dr["DELI_PT_HAL"].ToString(),
                    TOTAL = dr["TOTAL"].ToString()
                });
            }

            dr.Close();
            _tran.Transaction_Commit();
            _tran.ConnectionClose();

            return Task.FromResult(result);
        }
    }
}
