using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.EMMA;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Domain.Entities.Current;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace ERP.Application.Handlers
{
    public class ConnectivityReportHandler : 
        IRequestHandler<GetConnectivityReportZonesQuery, HandlerResult<object>>,
        IRequestHandler<GetConnectivityReportBranchDetailsQuery, HandlerResult<object>>,
        IRequestHandler<GetConnectivityReportExportQuery, HandlerResult<List<ConnectivityReportFeildDto>>>
    {
        private readonly ERPContext _context;

        public ConnectivityReportHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<HandlerResult<object>> Handle(GetConnectivityReportZonesQuery request, CancellationToken cancellationToken)
        {
            
            try
            {
                var sql = "";

            // We use parameterized queries to prevent SQL Injection
            if (request.branchType == "CRPRT")
            {
                sql = @"SELECT DISTINCT NEW_ZONE VAL FROM BRANCH_MASTER WHERE NEW_ZONE IS NOT NULL AND ISACTIVE='Y' ORDER BY 1";
            }
            else
            {
                sql = @"SELECT DISTINCT NEW_ZONE VAL FROM BRANCH_MASTER 
            WHERE NEW_ZONE IS NOT NULL AND BRANCH_CODE IN (SELECT DISTINCT branch_code FROM EMP_Login_Access WHERE emp_code='" + request.empid + @"') ORDER BY 1";

            }


            var data = await _context.Database
                .SqlQueryRaw<ConnectivityReportZoneDto>(sql)
                .ToListAsync(cancellationToken);

                if (data != null)
                {
                    return HandlerResult<object>.SuccessResult(data);
                }
                else {
                    return HandlerResult<object>.Failure("Record not found");
                }
            }
            catch (Exception ex)
            {
                // Catch unexpected errors             
                return HandlerResult<object>.Failure("Handler Expection : " + ex.Message);
            }
        }

        public async Task<HandlerResult<object>> Handle(GetConnectivityReportBranchDetailsQuery request, CancellationToken cancellationToken)
        {
            try
            {
               
                string zoneListString = string.Join(",", request.request.ZoneList.Select(code => $"'{code}'"));

                var sql = "";
                if (request.request.BranchType == "CRPRT")
                {
                    sql = @"SELECT Branch_Code, Branch_Code+' - '+Branch_Name Branch FROM Branch_Master WHERE NEW_ZONE  in (" + zoneListString + ") and isactive='Y' order by Branch";
                }
                else
                {
                    sql = @"SELECT Branch_Code, Branch_Code+' - ' + Branch_Name Branch FROM Branch_Master WHERE BRANCH_CODE  in (SELECT DISTINCT branch_code FROM EMP_Login_Access WHERE emp_code = '" + request.request.EmpId + @"') and isactive = 'Y' order by Branch";

                }

                var data = await _context.Database
                .SqlQueryRaw<ConnectivityReportBranchDetailsDto>(sql)
                .ToListAsync(cancellationToken);

                if (data != null)
                {
                    return HandlerResult<object>.SuccessResult(data);
                }
                else
                {
                    return HandlerResult<object>.Failure("Record not found");
                }
            }
            catch (Exception ex)
            {
                // Catch unexpected errors             
                return HandlerResult<object>.Failure("Handler Expection : " + ex.Message);
            }
        }

        public async Task<HandlerResult<List<ConnectivityReportFeildDto>>> Handle(GetConnectivityReportExportQuery request, CancellationToken cancellationToken)
        {
            try
            {

                string where1 = "";
            string where2 = "";

            // string branches = string.Join(",", request.request.BranchCode);

            string branches = string.Join(",",
    request.request.BranchCode.Select(code => $"'{code}'")
);

            if (branches != "")
            {

                where1 += " and hs.Location IN (" + branches + ") ";
                where2 += " and hs.MNFFromBranch IN (" + branches + ") ";
            }


            if (request.request.StockType == "B")
            {
                where1 += " and dd.ORIGIN=hs.Location ";
                where2 += " and dd.ORIGIN=hs.MNFFromBranch ";
            }
            if (request.request.StockType == "H")
            {
                where1 += " and dd.DESTINATION!=hs.Location and dd.ORIGIN!=hs.Location ";
                where2 += " and dd.DESTINATION!=hs.MNFFromBranch and dd.ORIGIN!=hs.MNFFromBranch ";
            }



            var sql = GetQuery(where1, where2);


            using var cmd = _context.Database.GetDbConnection().CreateCommand();
            cmd.CommandText = sql;

            _context.Database.OpenConnection();
            var list = new List<ConnectivityReportFeildDto>();
            try
            {
                using var reader = cmd.ExecuteReader();
               

                while (reader.Read())
                {
                    list.Add(new ConnectivityReportFeildDto
                    {

                        DwbNo = reader["DWB No"]?.ToString(),
                        ConsignorName = reader["Consignor_Name"]?.ToString(),
                        ConsigneeName = reader["Consginee_Name"]?.ToString(),
                        TypeOfStock = reader["Type of Stock"]?.ToString(),
                        BookingDate = reader["Booking Date"]?.ToString(),
                        ActualBuiltyDate = reader["Actual Builty Date"]?.ToString(),
                        OriginZone = reader["Origin Zone"]?.ToString(),
                        Origin = reader["Origin"]?.ToString(),
                        DestinationZone = reader["Destination Zone"]?.ToString(),
                        Destination = reader["Destination"]?.ToString(),
                        BookingBasis = reader["Booking Basis"]?.ToString(),
                        Mode = reader["Mode"]?.ToString(),
                        ActualWeight = reader["Act. Wt."]?.ToString(),
                        Pkgs = reader["Pkgs"]?.ToString(),
                        Qty = reader["QTY"]?.ToString(),
                        ReceivedDate = reader["Received Date"]?.ToString(),
                        AtRestDays = reader["At Rest Days"]?.ToString(),
                        CurrentLocation = reader["Current Location"]?.ToString(),
                        Zone = reader["Zone"]?.ToString(),
                        Status = reader["Status"]?.ToString(),
                        PodStatus = reader["POD Status"]?.ToString()
                    });
                }
            }
            catch (Exception)
            {
            }
            _context.Database.CloseConnection();

           // return list;

                if (list.Count != null)
                {
                    return HandlerResult<List<ConnectivityReportFeildDto>>.SuccessResult(list);
                }
                else
                {
                    return HandlerResult<List<ConnectivityReportFeildDto>>.Failure("Record not found");
                }
            }
            catch (Exception ex)
            {
                // Catch unexpected errors             
                return HandlerResult<List<ConnectivityReportFeildDto>>.Failure("Handler Expection : " + ex.Message);
            }
        }

        private string GetQuery(string where1, string where2)
        {
            string str = @";WITH DWB AS (
            select dd.Dwbno as 'DWB No',dd.SHIPPER_CODE,dd.CONSIGNEE_CODE, convert(varchar,dd.DWB_DATE,106) as 'Booking Date', dd.Origin, dd.Destination 
            , dd.PAYMENT_TYPE as 'Booking Basis', dd.PRODUCT_CODE, 
            dd.ACTUALWEIGHT as 'Act. Wt.', dd.TOTAL_PCS as 'Pkgs', 'At Rest' as 'Status'  ,convert(varchar,dd.ACTUAL_BUILTY_DATE,106) as ACTUAL_BUILTY_DATE
            from DWB_DATA dd 
            where dd.DELIVERY_TIME is null and dd.PRODUCT_CODE<>'Cancel' AND dd.PAYMENT_TYPE!='CANCEL'
            )
            ,LOC AS (
            SELECT A.IN_DATE AS 'Received Date',DATEDIFF(dd,A.In_Date,getdate()) as 'At Rest Days',A.Location as 'Current Location',CASE WHEN A.OUT_MANIFEST IS NULL THEN A.LOCATION ELSE NULL END LOCATION,A.DWBNO,A.IN_DATE,
            CASE WHEN A.OUT_MANIFEST IS NULL THEN 'At Rest' WHEN A.OUT_MANIFEST IS NOT NULL AND MNF.MANIFESTTYPE='DC' THEN 'Out For Delivery' ELSE 'Intransit' END STATUS,BM.New_Zone
            FROM HUBSTOCK A JOIN HUBSTOCK B ON (A.DWBNO=B.DWBNO) LEFT JOIN MNFHEADER MNF ON (A.OUT_MANIFEST=MNF.MNFHDRID) 
            LEFT JOIN BRANCH_MASTER BM ON (A.LOCATION=BM.BRANCH_CODE)
            WHERE A.Out_Manifest IS NULL 
            GROUP BY A.DWBNO,A.OUT_MANIFEST,A.LOCATION,A.ENTRY_ON,MNF.MANIFESTTYPE,A.IN_DATE,BM.New_Zone HAVING A.ENTRY_ON=MAX(B.ENTRY_ON)
            )
            ,QUTY AS (SELECT SUM(ITEMQTY) QTY,DWBNO FROM DWBITEMDETAILS GROUP BY DWBNO
            )
            SELECT dd.[DWB No],CM.CUSTOMER_NAME Consignor_Name,CM1.CUSTOMER_NAME Consginee_Name,case when dd.ORIGIN=hs.LOCATION then 'Booking' when dd.DESTINATION=hs.Location then 'Delivery' else 'HUB' end as 'Type of Stock',
            dd.[Booking Date],dd.ACTUAL_BUILTY_DATE [Actual Builty Date],BMF.NEW_ZONE[Origin Zone],dd.ORIGIN [Origin],BMD.NEW_ZONE[Destination Zone],dd.DESTINATION [Destination]
            ,dd.[Booking Basis],
            dd.PRODUCT_CODE as Mode,dd.[Act. Wt.],dd.Pkgs,QUTY.QTY,hs.[Received Date],hs.[At Rest Days],hs.[Current Location],hs.New_Zone Zone,dd.Status
            ,(SELECT top 1 case when STATUS='N' then 'Pending' else 'Received' end as status FROM POD_CODDISPATCH_HEAD PCD join POD_CODDISPATCH PC on(PCD.REFERENCENO=PC.REFERENCENO) where PCD.Type='POD' and PC.DOCKETNO=dd.[DWB No] order by PCD.REFERENCENO desc) [POD Status]
            FROM DWB dd JOIN LOC hs ON (dd.[DWB No]=hs.Dwbno)
			LEFT JOIN BRANCH_MASTER BMF ON (DD.ORIGIN=BMF.BRANCH_CODE)
			LEFT JOIN BRANCH_MASTER BMD ON (DD.DESTINATION=BMD.BRANCH_CODE)
            LEFT JOIN QUTY ON (dd.[DWB No]=QUTY.Dwbno)
			LEFT JOIN CUSTOMER CM ON (DD.SHIPPER_CODE=CM.CUSTOMER_CODE)
			LEFT JOIN CUSTOMER CM1 ON (DD.CONSIGNEE_CODE=CM1.CUSTOMER_CODE)
            WHERE 1=1";
            str += where1;
            str += @"union
           select dd.Dwbno as 'DWB No', CONVERT (NVARCHAR, dd.SHIPPER_CODE), CONVERT (NVARCHAR, dd.CONSIGNEE_CODE),case when dd.ORIGIN=hs.MNFFromBranch then 'Booking' when dd.DESTINATION=hs.MNFFromBranch then 'Delivery' else 'HUB' end as 'Type of Stock', 
                    convert(varchar,dd.DWB_DATE,106) as 'Booking Date',convert(varchar,dd.ACTUAL_BUILTY_DATE,106) [Actual Builty Date],BMF.NEW_ZONE, dd.Origin,BMD.NEW_ZONE, dd.Destination,dd.PAYMENT_TYPE as 'Booking Basis', 
                    dd.PRODUCT_CODE as 'Mode', (dd.ACTUALWEIGHT/dd.TOTAL_PCS)*hs.shortPcs as 'Act. Wt.', hs.shortPcs as 'Pkgs', ((select sum(ItemQty) from DWBItemDetails did where did.Dwbno=dd.DWBNO)/dd.TOTAL_PCS)*hs.shortPcs as 'Qty', 
                    convert(varchar,mh.Ack_Date,106) as 'Received Date', DATEDIFF(dd,mh.Ack_Date,getdate()) as 'At Rest Days', hs.MNFFromBranch as 'Current Location',bm.zone as [Zone], 'At Rest' as 'Status'
                     ,(SELECT top 1 case when STATUS='N' then 'Pending' else 'Received' end as status FROM POD_CODDISPATCH_HEAD PCD join POD_CODDISPATCH PC on(PCD.REFERENCENO=PC.REFERENCENO) where PCD.Type='POD' and PC.DOCKETNO=dd.DWBNO order by PCD.REFERENCENO desc) [POD Status]
                    from DWB_DATA dd join partChallanReceive hs on(dd.DWBNO=hs.Dwbno) LEFT JOIN Branch_Master bm on (hs.MNFFromBranch=bm.Branch_Code)
					LEFT JOIN BRANCH_MASTER BMF ON (DD.ORIGIN=BMF.BRANCH_CODE)
			        LEFT JOIN BRANCH_MASTER BMD ON (DD.DESTINATION=BMD.BRANCH_CODE)
					join MnfHeader mh on(mh.mnfhdrid=hs.mnfno) 
                    where dd.DELIVERY_TIME is null and dd.PRODUCT_CODE<>'Cancel' AND dd.PAYMENT_TYPE!='CANCEL'";
            str += where2;

            str += "order by [Current Location],[Received Date] desc, ORIGIN, [Booking Date], [DWB No]";

            
            return str;
        }
    }
}
