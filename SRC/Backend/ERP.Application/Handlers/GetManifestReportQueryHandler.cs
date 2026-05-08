using MediatR;
using ERP.Application.Queries;
using Microsoft.EntityFrameworkCore;
using System.Data;
using Microsoft.Data.SqlClient;
using ERP.Infrastructure.Data;
using ERP.Application.DTOs;

namespace ERP.Application.Handlers
{
    public class GetManifestReportQueryHandler : IRequestHandler<GetManifestReportQuery, IEnumerable<ManifestReportDto>>
    {
        private readonly ERPContext _context;

        public GetManifestReportQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ManifestReportDto>> Handle(GetManifestReportQuery request, CancellationToken cancellationToken)
        {
            if (!request.BranchCodes.Any())
            {
                return Enumerable.Empty<ManifestReportDto>();
            }

            string branchCodeCsv = string.Join(",", request.BranchCodes.Select(code => $"'{code}'"));

            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@FromDate", request.FromDate.Date),
                new SqlParameter("@ToDate", request.ToDate.Date),
            };

            string manifestType = request.ReportType == "P" ? "PC" : "DC";
            string sqlQuery;

            if (request.ReportType == "P")
            {
                sqlQuery = $@"
                ;WITH CTE AS (
                    select V.vehicle_no AS [VehicleNumber], DWB.DWBNO AS [DwbNo], DWB.PRODUCT_CODE AS [ProductCode], DWB.ACTUALWEIGHT AS [ActualWeight],
                        BM.NEW_ZONE AS [Zone], BM.Branch_Code AS [Brn], DWB.SHIPPER_CODE AS [ShipperCode], DWB.CONSIGNEE_CODE AS [ConsigneeCode]
                        , CLN.ManifestType, CLN.MnfHdrId, CAST(CLN.MANIFESTDATE AS DATE) AS [CLN_DATE], TCS.lorry_hire, TCS.Total
                    from Vehicle_Master V 
                    JOIN MnfHeader CLN ON (V.vehicle_no=CLN.LorryId AND CAST(CLN.ManifestDate AS DATE) BETWEEN @FromDate AND @ToDate AND CLN.ManifestType IN ('PC'))
                    JOIN BRANCH_MASTER BM ON (CLN.FromBrn=BM.Branch_Code)
                    JOIN Tblmnfdetail CLNDTL ON (CLN.MnfHdrId=CLNDTL.MnfHdrId)
                    JOIN DWB_DATA DWB ON (CLNDTL.Dwbno=DWB.DWBNO AND DWB.PAYMENT_TYPE NOT IN ('WRITEOFF','CANCEL'))
                    LEFT JOIN FLEET_EXPENSE_MASTER FEM ON (V.vehicle_no=FEM.VEHICLE_NO)
                    LEFT JOIN TCS_Entry TCS ON (CLN.REFNO=TCS.TCS_NO)
                    where V.Vendor_Code is null and V.IsActive='Y' AND FEM.VEHICLE_NO IS NULL
                    AND V.vehicle_no NOT IN ('SELF') AND BM.Branch_Code in ({branchCodeCsv})
                    )
                SELECT
                    A.ZONE,
                    A.BRN AS [Branch],
                    A.CLN_DATE AS [Date],
                    '{request.ReportType}' AS [ReportType],

                    COUNT(DISTINCT CASE WHEN A.ManifestType='PC' THEN A.VehicleNumber ELSE NULL END) AS [VehicleCount],
                    COUNT(DISTINCT CASE WHEN A.ManifestType='PC' THEN A.MnfHdrId ELSE NULL END) AS [ManifestCount],
                    COUNT(DISTINCT CASE WHEN A.ManifestType='PC' THEN A.DwbNo ELSE NULL END) AS [DocketCount],
                    COUNT(DISTINCT CASE WHEN A.ManifestType='PC' THEN A.ShipperCode ELSE NULL END) AS [ConsignorConsigneeCount],
                    ISNULL(SUM(CASE WHEN A.ManifestType='PC' THEN ISNULL(A.ActualWeight,0) ELSE NULL END),0) AS [TotalWeight], 
        
                    COUNT(DISTINCT CASE WHEN A.ProductCode='ROAD' AND A.ManifestType='PC' THEN A.DwbNo ELSE NULL END) AS [RoadDocketCount],
                    ISNULL(SUM(CASE WHEN A.ProductCode='ROAD' AND A.ManifestType='PC' THEN A.ActualWeight ELSE NULL END),0) AS [RoadWeight],
        
                    COUNT(DISTINCT CASE WHEN A.ProductCode='AIR' OR A.ProductCode='CARGO' AND A.ManifestType='PC' THEN A.DwbNo ELSE NULL END) AS [AirDocketCount],
                    ISNULL(SUM(CASE WHEN A.ProductCode='AIR' OR A.ProductCode='CARGO' AND A.ManifestType='PC' THEN A.ActualWeight ELSE NULL END),0) AS [AirWeight],
        
                    COUNT(DISTINCT CASE WHEN A.ProductCode='TRAIN' AND A.ManifestType='PC' THEN A.DwbNo ELSE NULL END) AS [TrainDocketCount],
                    ISNULL(SUM(CASE WHEN A.ProductCode='TRAIN' AND A.ManifestType='PC' THEN A.ActualWeight ELSE NULL END),0) AS [TrainWeight],
        
                    COUNT(DISTINCT CASE WHEN A.ProductCode='EXP' AND A.ManifestType='PC' THEN A.DwbNo ELSE NULL END) AS [ExpDocketCount],
                    ISNULL(SUM(CASE WHEN A.ProductCode='EXP' AND A.ManifestType='PC' THEN A.ActualWeight ELSE NULL END),0) AS [ExpWeight],
        
                    COUNT(DISTINCT CASE WHEN A.ProductCode NOT IN ('ROAD','AIR','TRAIN','EXP','CARGO') AND A.ManifestType='PC' THEN A.DwbNo ELSE NULL END) AS [OtherDocketCount],
                    ISNULL(SUM(CASE WHEN A.ProductCode NOT IN ('ROAD','AIR','TRAIN','EXP','CARGO') AND A.ManifestType='PC' THEN A.ActualWeight ELSE NULL END),0) AS [OtherWeight]
                FROM CTE AS A
                GROUP BY A.ZONE,A.BRN,A.CLN_DATE
                ORDER BY 1,3
                ";
            }
            else // ReportType == "D"
            {
                sqlQuery = $@"
                ;WITH CTE AS (
                    select V.vehicle_no AS [VehicleNumber], DWB.DWBNO AS [DwbNo], DWB.PRODUCT_CODE AS [ProductCode], DWB.ACTUALWEIGHT AS [ActualWeight],
                        BM.NEW_ZONE AS [Zone], BM.Branch_Code AS [Brn], DWB.SHIPPER_CODE AS [ShipperCode], DWB.CONSIGNEE_CODE AS [ConsigneeCode]
                        , CLN.ManifestType, CLN.MnfHdrId, CAST(CLN.MANIFESTDATE AS DATE) AS [CLN_DATE], TCS.lorry_hire, TCS.Total
                    from Vehicle_Master V 
                    JOIN MnfHeader CLN ON (V.vehicle_no=CLN.LorryId AND CAST(CLN.ManifestDate AS DATE) BETWEEN @FromDate AND @ToDate AND CLN.ManifestType IN ('DC'))
                    JOIN BRANCH_MASTER BM ON (CLN.FromBrn=BM.Branch_Code)
                    JOIN Tblmnfdetail CLNDTL ON (CLN.MnfHdrId=CLNDTL.MnfHdrId)
                    JOIN DWB_DATA DWB ON (CLNDTL.Dwbno=DWB.DWBNO AND DWB.PAYMENT_TYPE NOT IN ('WRITEOFF','CANCEL'))
                    LEFT JOIN FLEET_EXPENSE_MASTER FEM ON (V.vehicle_no=FEM.VEHICLE_NO)
                    LEFT JOIN TCS_Entry TCS ON (CLN.REFNO=TCS.TCS_NO)
                    where V.Vendor_Code is null and V.IsActive='Y' AND FEM.VEHICLE_NO IS NULL
                    AND V.vehicle_no NOT IN ('SELF') AND BM.Branch_Code in ({branchCodeCsv})
                )
                SELECT
                    A.ZONE,
                    A.BRN AS [Branch],
                    A.CLN_DATE AS [Date],
                    '{request.ReportType}' AS [ReportType],

                    COUNT(DISTINCT CASE WHEN A.ManifestType='DC' THEN A.VehicleNumber ELSE NULL END) AS [VehicleCount],
                    COUNT(DISTINCT CASE WHEN A.ManifestType='DC' THEN A.MnfHdrId ELSE NULL END) AS [ManifestCount],
                    COUNT(DISTINCT CASE WHEN A.ManifestType='DC' THEN A.DwbNo ELSE NULL END) AS [DocketCount],
                    COUNT(DISTINCT CASE WHEN A.ManifestType='DC' THEN A.ConsigneeCode ELSE NULL END) AS [ConsignorConsigneeCount],
                    ISNULL(SUM(CASE WHEN A.ManifestType='DC' THEN ISNULL(A.ActualWeight,0) ELSE NULL END),0) AS [TotalWeight], 
        
                    COUNT(DISTINCT CASE WHEN A.ProductCode='ROAD' AND A.ManifestType='DC' THEN A.DwbNo ELSE NULL END) AS [RoadDocketCount],
                    ISNULL(SUM(CASE WHEN A.ProductCode='ROAD' AND A.ManifestType='DC' THEN A.ActualWeight ELSE NULL END),0) AS [RoadWeight],
        
                    COUNT(DISTINCT CASE WHEN A.ProductCode='AIR' OR A.ProductCode='CARGO' AND A.ManifestType='DC' THEN A.DwbNo ELSE NULL END) AS [AirDocketCount],
                    ISNULL(SUM(CASE WHEN A.ProductCode='AIR' OR A.ProductCode='CARGO' AND A.ManifestType='PC' THEN A.ActualWeight ELSE NULL END),0) AS [AirWeight],
        
                    COUNT(DISTINCT CASE WHEN A.ProductCode='TRAIN' AND A.ManifestType='DC' THEN A.DwbNo ELSE NULL END) AS [TrainDocketCount],
                    ISNULL(SUM(CASE WHEN A.ProductCode='TRAIN' AND A.ManifestType='DC' THEN A.ActualWeight ELSE NULL END),0) AS [TrainWeight],
        
                    COUNT(DISTINCT CASE WHEN A.ProductCode='EXP' AND A.ManifestType='DC' THEN A.DwbNo ELSE NULL END) AS [ExpDocketCount],
                    ISNULL(SUM(CASE WHEN A.ProductCode='EXP' AND A.ManifestType='DC' THEN A.ActualWeight ELSE NULL END),0) AS [ExpWeight],
        
                    COUNT(DISTINCT CASE WHEN A.ProductCode NOT IN ('ROAD','AIR','TRAIN','EXP','CARGO') AND A.ManifestType='DC' THEN A.DwbNo ELSE NULL END) AS [OtherDocketCount],
                    ISNULL(SUM(CASE WHEN A.ProductCode NOT IN ('ROAD','AIR','TRAIN','EXP','CARGO') AND A.ManifestType='DC' THEN A.ActualWeight ELSE NULL END),0) AS [OtherWeight]
                FROM CTE AS A
                GROUP BY A.ZONE,A.BRN,A.CLN_DATE
                ORDER BY 1,3
                ";
            }

            var reportData = await _context.Database
                .SqlQueryRaw<ManifestReportDto>(sqlQuery, parameters.ToArray())
                .ToListAsync(cancellationToken);

            return reportData;
        }
    }
}
