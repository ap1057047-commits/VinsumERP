using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Text;

namespace ERP.Application.Handlers
{
    public class MonthWiseBillAmountHandler :
        IRequestHandler<GetMonthWiseBillingReportQuery, List<Dictionary<string, object>>>,
        IRequestHandler<GetBookingReportQuery, List<Dictionary<string, object>>>,
        IRequestHandler<GetBookingDetailReportQuery, List<Dictionary<string, object>>>,
        IRequestHandler<GetUnbilledDeliveredReportQuery, List<Dictionary<string, object>>>,
        IRequestHandler<GetTotalUnbilledReportQuery, List<Dictionary<string, object>>>,
        IRequestHandler<ExportMonthWiseReportCommand, MonthWiseBillAmountExportResponse>
    {
        private readonly ERPContext _context;

        public MonthWiseBillAmountHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<Dictionary<string, object>>> Handle(GetMonthWiseBillingReportQuery request, CancellationToken cancellationToken)
        {
            var query = GetBillingQuery(request.Month);
            return await ExecuteQueryAsync(query, 120, cancellationToken);
        }

        public async Task<List<Dictionary<string, object>>> Handle(GetBookingReportQuery request, CancellationToken cancellationToken)
        {
            var query = GetBookingTotalQuery(request.Month);
            return await ExecuteQueryAsync(query, 120, cancellationToken);
        }

        public async Task<List<Dictionary<string, object>>> Handle(GetBookingDetailReportQuery request, CancellationToken cancellationToken)
        {
            var query = GetBookingDetailQuery(request.Month);
            return await ExecuteQueryAsync(query, 120, cancellationToken);
        }

        public async Task<List<Dictionary<string, object>>> Handle(GetUnbilledDeliveredReportQuery request, CancellationToken cancellationToken)
        {
            var query = GetUnbilledDeliveredQuery();
            return await ExecuteQueryAsync(query, 120, cancellationToken);
        }

        public async Task<List<Dictionary<string, object>>> Handle(GetTotalUnbilledReportQuery request, CancellationToken cancellationToken)
        {
            var query = GetTotalUnbilledQuery(request.Month);
            return await ExecuteQueryAsync(query, 120, cancellationToken);
        }

        public async Task<MonthWiseBillAmountExportResponse> Handle(ExportMonthWiseReportCommand request, CancellationToken cancellationToken)
        {
            string query = request.ReportType switch
            {
                "BL" => GetBillingQuery(request.Month),
                "BK" => GetBookingDetailQuery(request.Month),
                "TUBD" => GetUnbilledDeliveredQuery(),
                "TUB" => GetTotalUnbilledQuery(request.Month),
                _ => throw new Exception("Invalid report type")
            };

            var dt = await GetDataTableAsync(query, 120, cancellationToken);
            var csv = DataTableToCsv(dt);
            var bytes = Encoding.UTF8.GetBytes(csv);
            var fileName = $"MonthWiseBillReport_{request.ReportType}_{DateTime.Now:ddMMMyyyy}.csv";

            return new MonthWiseBillAmountExportResponse
            {
                FileContent = bytes,
                FileName = fileName
            };
        }

        private async Task<List<Dictionary<string, object>>> ExecuteQueryAsync(string sql, int timeout, CancellationToken cancellationToken)
        {
            var dt = await GetDataTableAsync(sql, timeout, cancellationToken);
            var result = new List<Dictionary<string, object>>();
            foreach (DataRow row in dt.Rows)
            {
                var dict = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    dict[col.ColumnName] = row[col] == DBNull.Value ? null : row[col];
                }
                result.Add(dict);
            }
            return result;
        }

        private async Task<DataTable> GetDataTableAsync(string sql, int timeout, CancellationToken cancellationToken)
        {
            var dt = new DataTable();
            var conn = _context.Database.GetDbConnection();
            var wasOpen = conn.State == ConnectionState.Open;

            try
            {
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.CommandTimeout = timeout;
                    if (!wasOpen) await conn.OpenAsync(cancellationToken);
                    using (var da = new SqlDataAdapter((SqlCommand)cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            finally
            {
                if (!wasOpen && conn.State == ConnectionState.Open)
                {
                    await conn.CloseAsync();
                }
            }

            return dt;
        }

        private string DataTableToCsv(DataTable dt)
        {
            var sb = new StringBuilder();
            var columnNames = dt.Columns.Cast<DataColumn>().Select(column => column.ColumnName);
            sb.AppendLine(string.Join(",", columnNames));

            foreach (DataRow row in dt.Rows)
            {
                var fields = row.ItemArray.Select(field =>
                {
                    var value = field?.ToString() ?? "";
                    if (value.Contains(",") || value.Contains("\"") || value.Contains("\n"))
                    {
                        value = "\"" + value.Replace("\"", "\"\"") + "\"";
                    }
                    return value;
                });
                sb.AppendLine(string.Join(",", fields));
            }

            return sb.ToString();
        }

        private string GetBillingQuery(string month)
        {
            return $@"SELECT DISTINCT BILL.GroupInvNumber [Bill_No],'VINSUM' COMPANY
            ,case when DWB.PRODUCT_CODE='PKG' then DWB.PRODUCT_CODE else 'ROAD' end [BILL_TYPE]
            ,BILL.Invoice_date [Bill_Date],BILL.CustomerName CUSTOMER_NAME
			,BILL.BillAmount[BL_AMT_WTHOUT_GST],BILL.GSTAMT,BILL.TotalAmount [Bill_AMT_WTH_GST],CH.CreditNote_Date
            ,isnull(PAY.CREDIT_NOTE_AMOUNT,0) [CreditNote_Deduction]
			,isnull(PAY.MR_AMOUNT,0)[MR_AMOUNT]
            ,ISNULL(isnull(BILL.TotalAmount,0)-isnull(PAY.CREDIT_NOTE_AMOUNT,0),0) [BILLING_AMT]
            FROM (SELECT BH.GroupInvNumber,FORMAT(BH.InvoiceDate,'dd-MMM-yyyy')Invoice_date,BH.Tax1+BH.Tax2+BH.Tax3 AS GSTAMT,BH.BillAmount,BH.TotalAmount TotalAmount,BH.CustomerName
            FROM  BillHeader BH WHERE BH.Invoice_Type='R' and format(BH.InvoiceDate,'MMM-yyyy')='{month}') 
			as BILL join (SELECT D.DWBNO,BD.GroupInvNumber,BD.InvoiceDate,D.PRODUCT_CODE,D.PAYMENT_TYPE FROM DWB_DATA D
            JOIN CUSTOMER CP WITH(NOLOCK) ON (CP.CUSTOMER_CODE=D.BILL_CUSTOMER_CODE)
			LEFT JOIN BillDetail BD ON (D.DWBNO=BD.DWBNO) WHERE PAYMENT_TYPE IN ('TBB','BOD') 
            AND CP.CUSTOMER_CODE not in (select CUSTOMER_CODE from Customer where CUSTOMER_NAME like '%vinsum%'))as DWB on (DWB.GROUPINVNUMBER = BILL.GroupInvNumber) 
			LEFT JOIN (SELECT PA.GroupInvNumber,ISNULL(SUM(PA.TotalDeduction),0)[CREDIT_NOTE_AMOUNT],ISNULL(sum(PA.AdjustedAmount),0)[MR_AMOUNT]
            FROM PaymentAdjustment PA LEFT JOIN CreditNote_Detail CD ON (CD.CreditNote_No=PA.MR_NO) group by PA.GroupInvNumber)AS PAY ON (PAY.GroupInvNumber=BILL.GroupInvNumber)
			LEFT JOIN (SELECT InvoiceNumber,MAX(CreditNote_No)AS CreditNote_No,MAX(FORMAT(CreditNote_Date,'dd-MMM-yyyy'))[CreditNote_Date] FROM CreditNote_Header WHERE Approval_Flag<>'R' AND FORMAT(InvoiceDate,'MMM-yyyy')='{month}'
            GROUP BY  InvoiceNumber) as CH ON (PAY.GroupInvNumber=CH.InvoiceNumber)
			UNION ALL
			SELECT DISTINCT BILL.GroupInvNumber [Bill_No],'SCM' COMPANY
            ,case when DWB.PRODUCT_CODE='PKG' then DWB.PRODUCT_CODE else 'ROAD' end [BILL_TYPE]
            ,BILL.Invoice_date [Bill_Date],CASE WHEN CH.CreditNote_Date IS NOT NULL THEN BILL.CustomerName ELSE '' END AS CUSTOMER_NAME
			,BILL.BillAmount[BL_AMT_WTHOUT_GST],BILL.GSTAMT,BILL.TotalAmount [Bill_AMT_WTH_GST],CH.CreditNote_Date
            ,isnull(PAY.CREDIT_NOTE_AMOUNT,0) [CreditNote_Deduction]
			,isnull(PAY.MR_AMOUNT,0)[MR_AMOUNT]
            ,ISNULL(isnull(BILL.TotalAmount,0)-isnull(PAY.CREDIT_NOTE_AMOUNT,0),0) [BILLING_AMT]
            FROM (SELECT BH.GroupInvNumber,FORMAT(BH.InvoiceDate,'dd-MMM-yyyy')Invoice_date,BH.Tax1+BH.Tax2+BH.Tax3 AS GSTAMT,BH.BillAmount,BH.TotalAmount TotalAmount,BH.CustomerName
            FROM  ASCMLLP.DBO.BillHeader BH WHERE BH.Invoice_Type='R' and format(BH.InvoiceDate,'MMM-yyyy')='{month}') as BILL join 
            (SELECT D.DWBNO,BD.GroupInvNumber,BD.InvoiceDate,D.PRODUCT_CODE,D.PAYMENT_TYPE FROM ASCMLLP.DBO.DWB_DATA D
            JOIN ASCMLLP.DBO.CUSTOMER CP WITH(NOLOCK) ON (CP.CUSTOMER_CODE=D.BILL_CUSTOMER_CODE) LEFT JOIN ASCMLLP.DBO.BillDetail BD ON (D.DWBNO=BD.DWBNO) WHERE PAYMENT_TYPE IN ('TBB','BOD') 
            AND CP.CUSTOMER_CODE not in (select CUSTOMER_CODE from ASCMLLP.DBO.Customer where (CUSTOMER_NAME LIKE '%SCM%' or CUSTOMER_NAME LIKE '%vinsum%') AND PAN_NUMBER IS NOT NULL)
            ) as DWB on (DWB.GROUPINVNUMBER = BILL.GroupInvNumber) LEFT JOIN
            (SELECT PA.GroupInvNumber,ISNULL(SUM(PA.TotalDeduction),0)[CREDIT_NOTE_AMOUNT],ISNULL(sum(PA.AdjustedAmount),0)[MR_AMOUNT]
            FROM ASCMLLP.DBO.PaymentAdjustment PA LEFT JOIN ASCMLLP.DBO.CreditNote_Detail CD ON (CD.CreditNote_No=PA.MR_NO) group by PA.GroupInvNumber)AS PAY ON (PAY.GroupInvNumber=BILL.GroupInvNumber)LEFT JOIN
            (SELECT InvoiceNumber,MAX(CreditNote_No)AS CreditNote_No,MAX(FORMAT(CreditNote_Date,'dd-MMM-yyyy'))[CreditNote_Date] FROM ASCMLLP.DBO.CreditNote_Header WHERE Approval_Flag<>'R' AND FORMAT(InvoiceDate,'MMM-yyyy')='{month}'
            GROUP BY  InvoiceNumber) as CH ON (PAY.GroupInvNumber=CH.InvoiceNumber)
			UNION ALL
			SELECT DISTINCT BILL.GroupInvNumber [Bill_No],'AXP' COMPANY
            ,case when DWB.PRODUCT_CODE='PKG' then DWB.PRODUCT_CODE else 'ROAD' end [BILL_TYPE]
            ,BILL.Invoice_date [Bill_Date],CASE WHEN CH.CreditNote_Date IS NOT NULL THEN BILL.CustomerName ELSE '' END AS CUSTOMER_NAME
			,BILL.BillAmount[BL_AMT_WTHOUT_GST],BILL.GSTAMT,BILL.TotalAmount [Bill_AMT_WTH_GST],CH.CreditNote_Date
            ,isnull(PAY.CREDIT_NOTE_AMOUNT,0) [CreditNote_Deduction]
			,isnull(PAY.MR_AMOUNT,0)[MR_AMOUNT]
            ,ISNULL(isnull(BILL.TotalAmount,0)-isnull(PAY.CREDIT_NOTE_AMOUNT,0),0) [BILLING_AMT]
            FROM (SELECT BH.GroupInvNumber,FORMAT(BH.InvoiceDate,'dd-MMM-yyyy')Invoice_date,BH.Tax1+BH.Tax2+BH.Tax3 AS GSTAMT,BH.BillAmount,BH.TotalAmount TotalAmount,BH.CustomerName
            FROM  dbo.BillHeader BH WHERE BH.Invoice_Type='R' and format(BH.InvoiceDate,'MMM-yyyy')='{month}') as BILL join 
            (SELECT D.DWBNO,BD.GroupInvNumber,BD.InvoiceDate,D.PRODUCT_CODE,D.PAYMENT_TYPE FROM dbo.DWB_DATA D
            JOIN dbo.CUSTOMER CP WITH(NOLOCK) ON (CP.CUSTOMER_CODE=D.BILL_CUSTOMER_CODE) LEFT JOIN dbo.BillDetail BD ON (D.DWBNO=BD.DWBNO) WHERE PAYMENT_TYPE IN ('TBB','BOD') 
            AND CP.CUSTOMER_CODE not in (select CUSTOMER_CODE from dbo.Customer where CUSTOMER_NAME like '%vinsum%')
            ) as DWB on (DWB.GROUPINVNUMBER = BILL.GroupInvNumber) LEFT JOIN
            (SELECT PA.GroupInvNumber,ISNULL(SUM(PA.TotalDeduction),0)[CREDIT_NOTE_AMOUNT],ISNULL(sum(PA.AdjustedAmount),0)[MR_AMOUNT]
            FROM dbo.PaymentAdjustment PA LEFT JOIN dbo.CreditNote_Detail CD ON (CD.CreditNote_No=PA.MR_NO) group by PA.GroupInvNumber)AS PAY ON (PAY.GroupInvNumber=BILL.GroupInvNumber)LEFT JOIN
            (SELECT InvoiceNumber,MAX(CreditNote_No)AS CreditNote_No,MAX(FORMAT(CreditNote_Date,'dd-MMM-yyyy'))[CreditNote_Date] FROM dbo.CreditNote_Header WHERE Approval_Flag<>'R' AND FORMAT(InvoiceDate,'MMM-yyyy')='{month}'
            GROUP BY  InvoiceNumber) as CH ON (PAY.GroupInvNumber=CH.InvoiceNumber)
			ORDER BY 2 DESC,BILL.Invoice_date";
        }

        private string GetBookingTotalQuery(string month)
        {
            return $@"SELECT 'Vinsum'[Company], COUNT(DWB_DETAIL.DWB_NUMBER)[Docket_Count],SUM(DWB_CHARGE.Charge_Amount)[Booking_Amount] FROM
            (
            SELECT dwb.DWBNO[DWB_NUMBER]
            FROM DWB_DATA DWB
            WHERE format(DWB.DWB_DATE,'MMM-yyyy')='{month}'
            AND PAYMENT_TYPE IN ('TBB','BOD') AND DWB.PRODUCT_CODE NOT IN ('PKG')
            AND DWB.BILL_CUSTOMER_CODE NOT IN (SELECT CUSTOMER_CODE FROM Customer WHERE CUSTOMER_NAME LIKE '%VINSUM%' and CUSTOMER_NAME not LIKE '%CARE OF VINSUM%')
            ) AS DWB_DETAIL
            JOIN
            (
            SELECT DWB.DWBNO,SUM(ChargeAmount) as Charge_Amount FROM DWB_DATA DWB
            JOIN DWBChargesDetails DC ON (DC.Dwbno=DWB.DWBNO)
            GROUP BY DWB.DWBNO
            )AS DWB_CHARGE ON (DWB_DETAIL.DWB_NUMBER=DWB_CHARGE.DWBNO)
            UNION ALL
            SELECT 'SCM'[Company], COUNT(DWB_DETAIL.DWB_NUMBER)[Docket_Count],SUM(DWB_CHARGE.Charge_Amount)[Booking Amount] FROM
            (
            SELECT dwb.DWBNO[DWB_NUMBER]
            FROM ASCMLLP.dbo.DWB_DATA DWB
            WHERE format(DWB.DWB_DATE,'MMM-yyyy')='{month}'
            AND PAYMENT_TYPE IN ('TBB','BOD') AND DWB.PRODUCT_CODE NOT IN ('PKG')
            AND DWB.BILL_CUSTOMER_CODE NOT IN (SELECT CUSTOMER_CODE FROM ASCMLLP.dbo.Customer WHERE CUSTOMER_NAME LIKE '%VINSUM%' and CUSTOMER_NAME not LIKE '%CARE OF VINSUM%' OR  CUSTOMER_NAME  LIKE '%AXPRESS SCM LLP%')
            ) AS DWB_DETAIL
            JOIN
            (
            SELECT DWB.DWBNO,SUM(ChargeAmount) as Charge_Amount FROM ASCMLLP.dbo.DWB_DATA DWB
            JOIN ASCMLLP.dbo.DWBChargesDetails DC ON (DC.Dwbno=DWB.DWBNO)
            GROUP BY DWB.DWBNO
            )AS DWB_CHARGE ON (DWB_DETAIL.DWB_NUMBER=DWB_CHARGE.DWBNO)";
        }

        private string GetBookingDetailQuery(string month)
        {
            return $@"SELECT 'Vinsum' [Company],CAST(DWB.DWBNO AS nvarchar) [Docket_No],format(DWB.DWB_DATE,'dd-MMM-yyyy')[Docket_date],DWB.PAYMENT_TYPE[Basis],DWB.PRODUCT_CODE[Mode]
                ,SUM(ChargeAmount)[Booking_Amount]
                FROM DWB_DATA DWB
                join DWBChargesDetails DC WITH(NOLOCK) ON (DWB.DWBNO=DC.Dwbno)
                JOIN CUSTOMER CS WITH(NOLOCK) ON (CS.CUSTOMER_CODE=DWB.SHIPPER_CODE)
                JOIN CUSTOMER CC WITH(NOLOCK) ON (CC.CUSTOMER_CODE=DWB.CONSIGNEE_CODE)
                JOIN CUSTOMER BC WITH(NOLOCK) ON (BC.CUSTOMER_CODE=DWB.BILL_CUSTOMER_CODE)
                WHERE format(DWB.DWB_DATE,'MMM-yyyy')='{month}'
                AND PAYMENT_TYPE IN ('TBB','BOD') AND DWB.PRODUCT_CODE NOT IN ('PKG')
                AND DWB.BILL_CUSTOMER_CODE NOT IN (SELECT CUSTOMER_CODE FROM Customer WHERE CUSTOMER_NAME LIKE '%VINSUM%' and CUSTOMER_NAME not LIKE '%CARE OF VINSUM%')
                GROUP BY DWB.DWBNO,DWB.DWB_DATE,DWB.PAYMENT_TYPE,DWB.PRODUCT_CODE
                UNION ALL
                SELECT 'SCM' [Company],DWB.DWBNO [Docket_No],format(DWB.DWB_DATE,'dd-MMM-yyyy')[Docket_date],DWB.PAYMENT_TYPE[Basis],DWB.PRODUCT_CODE[Mode]
                ,SUM(ChargeAmount)[Booking_Amount]
                FROM ASCMLLP.dbo.DWB_DATA DWB
                join ASCMLLP.dbo.DWBChargesDetails DC WITH(NOLOCK) ON (DWB.DWBNO=DC.Dwbno)
                JOIN ASCMLLP.dbo.CUSTOMER CS WITH(NOLOCK) ON (CS.CUSTOMER_CODE=DWB.SHIPPER_CODE)
                JOIN ASCMLLP.dbo.CUSTOMER CC WITH(NOLOCK) ON (CC.CUSTOMER_CODE=DWB.CONSIGNEE_CODE)
                JOIN ASCMLLP.dbo.CUSTOMER BC WITH(NOLOCK) ON (BC.CUSTOMER_CODE=DWB.BILL_CUSTOMER_CODE)
                WHERE format(DWB.DWB_DATE,'MMM-yyyy')='{month}'
                AND PAYMENT_TYPE IN ('TBB','BOD') AND DWB.PRODUCT_CODE NOT IN ('PKG')
                AND DWB.BILL_CUSTOMER_CODE NOT IN (SELECT CUSTOMER_CODE FROM ASCMLLP.dbo.Customer WHERE CUSTOMER_NAME LIKE '%VINSUM%' and CUSTOMER_NAME not LIKE '%CARE OF VINSUM%' OR  CUSTOMER_NAME  LIKE '%AXPRESS SCM LLP%')
                GROUP BY DWB.DWBNO,DWB.DWB_DATE,DWB.PAYMENT_TYPE,DWB.PRODUCT_CODE
                ORDER BY 1 DESC,3";
        }

        private string GetUnbilledDeliveredQuery()
        {
            return @"SELECT A.Bill_Customer_Code [Bill Customer Code], BILL.CUSTOMER_NAME [Bill Customer Name], CONCAT(A.Shipper_Code, ' - ', CNOR.CUSTOMER_NAME) Consignor, CONCAT(A.Consignee_Code, ' - ', CNEE.CUSTOMER_NAME) Consignee, 
                        A.DWBNO [DWB No.], CONVERT(VARCHAR, A.DWB_DATE, 106) [DWB Date], A.ORIGIN [Origin], A.DESTINATION [Destination], A.PRODUCT_CODE [Product Code], A.PAYMENT_TYPE [Payment Type], 
                        A.TOTAL_PCS [Total Pcs], A.CHARGABLE_WEIGHT [Charged Weight], SUM(ISNULL(B.ChargeAmount,0)) [Charged Amount], CASE WHEN DELIVERY_TIME IS NOT NULL THEN 'DELIVERED' ELSE 'NON_DELIVER' END [Dkt Status]
                        ,convert (varchar, DELIVERY_TIME,106) DeliveryDate,A.DELIVERY_BRN[Dly Branch]
						,case when P.STATUS is null then 'Not-Dispatch' else 'Not-Recived' end as [Pod Status]
                        FROM (DWB_DATA A LEFT OUTER JOIN DWBChargesDetails B ON A.DWBNO=B.DWBNO) 
						LEFT OUTER JOIN Customer BILL ON A.BILL_CUSTOMER_CODE=BILL.CUSTOMER_CODE    
						LEFT OUTER JOIN Customer CNOR ON A.Shipper_Code=CNOR.CUSTOMER_CODE    
						LEFT OUTER JOIN Customer CNEE ON A.Consignee_Code=CNEE.CUSTOMER_CODE
						LEFT OUTER JOIN (SELECT PC.DOCKETNO,PCH.STATUS,PCH.REFERENCENO,PCH.TYPE FROM POD_CODDISPATCH PC JOIN POD_CODDISPATCH_HEAD PCH WITH(NOLOCK) ON (PC.REFERENCENO=PCH.REFERENCENO ) WHERE PCH.Type='POD') P ON (A.DWBNO=P.DOCKETNO) 
						WHERE A.PAYMENT_TYPE NOT IN('FOC','CANCEL','WRITEOFF','WRITE OFF') AND A.PRODUCT_CODE NOT IN ('PKG')
						AND A.DELIVERY_TIME IS NOT NULL AND CAST(A.DELIVERY_TIME AS DATE)<=CAST(DATEADD(DD,-5,GETDATE()) AS DATE)
						AND (P.STATUS<>'Y' OR P.DOCKETNO IS NULL)
						AND NOT EXISTS(SELECT 'X' FROM BillDetail D WHERE D.Invoice_Type NOT IN('C') AND D.DWBNO=A.DWBNO) 
						GROUP BY A.Bill_Customer_Code, BILL.CUSTOMER_NAME, CONCAT(A.Shipper_Code, ' - ', CNOR.CUSTOMER_NAME), CONCAT(A.Consignee_Code, ' - ', CNEE.CUSTOMER_NAME),
                        A.DWBNO, A.DWB_DATE, A.ORIGIN, A.DESTINATION, A.PRODUCT_CODE, A.PAYMENT_TYPE, A.TOTAL_PCS, A.CHARGABLE_WEIGHT,A.DELIVERY_TIME,A.DELIVERY_BRN,P.STATUS
                        ORDER BY A.DWB_DATE, DESTINATION, ORIGIN,DeliveryDate";
        }

        private string GetTotalUnbilledQuery(string month)
        {
            var monthFilter = string.IsNullOrWhiteSpace(month) ? "" : $"AND FORMAT(DWB.DWB_DATE,'MMM-yyyy')='{month}'";

            return $@";WITH LOC AS 
            ( 
            SELECT CASE WHEN A.OUT_MANIFEST IS NULL THEN A.LOCATION ELSE ISNULL(GPS.ADDRESS,'-') END LOCATION,A.DWBNO,A.IN_DATE, 
            CASE WHEN A.OUT_MANIFEST IS NULL THEN 'At Rest' WHEN A.OUT_MANIFEST IS NOT NULL AND MNF.MANIFESTTYPE='DC' THEN 'Out For Delivery' ELSE 'Intransit' END STATUS 
            FROM HUBSTOCK A WITH (NOLOCK)   
            JOIN DWB_DATA DWB WITH(NOLOCK) ON (A.DWBNO=DWB.DWBNO) 
            JOIN HUBSTOCK B WITH (NOLOCK) ON (A.DWBNO=B.DWBNO)  
            LEFT JOIN MNFHEADER MNF WITH (NOLOCK) ON (A.OUT_MANIFEST=MNF.MNFHDRID)  
            LEFT JOIN FLEETX_GPS_TRACKING_DATA_VIEW GPS ON  (GPS.VEHICLE_NO=MNF.LORRYID) 
            GROUP BY A.DWBNO,A.OUT_MANIFEST,A.LOCATION,A.ENTRY_ON,MNF.MANIFESTTYPE,A.IN_DATE,GPS.ADDRESS HAVING A.ENTRY_ON=MAX(B.ENTRY_ON) 
            ),
            POD AS   
            ( 
            SELECT CONVERT(VARCHAR,PH.CREATEDDATE,106) POD_DISPATCH_DATE,CASE WHEN PH.DISPATCHMODE='M' THEN 'MANUAL' WHEN PH.DISPATCHMODE='C' THEN 'BY COURIER' WHEN PH.DISPATCHMODE='D' THEN 'BY DKT' ELSE '' END [DISPATCHMODE]
			,CASE WHEN PH.DISPATCHMODE='M' THEN CONVERT(VARCHAR,PH.CREATEDDATE,106) ELSE CONVERT(VARCHAR,PH.MODIFYDATE,106) END POD_RECV_DATE,PH.DISPATCHTO POD_RECV_BRANCH,PD.DOCKETNO, 
            CASE WHEN PH.STATUS='N' THEN 'Pending' else 'Received' END AS STATUS   
            FROM POD_CODDISPATCH_HEAD PH WITH(NOLOCK) 
            JOIN POD_CODDISPATCH PD WITH(NOLOCK) ON(PH.REFERENCENO=PD.REFERENCENO)  
            JOIN POD_CODDISPATCH PD1 WITH(NOLOCK) ON (PD.DOCKETNO=PD1.DOCKETNO AND PD.TYPE=PD1.TYPE) 
            JOIN POD_CODDISPATCH_HEAD PH1 WITH(NOLOCK) ON (PD1.REFERENCENO=PH1.REFERENCENO)  WHERE PH.TYPE='POD'  
            GROUP BY PH.CREATEDDATE,PH.MODIFYDATE,PH.DISPATCHTO,PD.DOCKETNO,PH.STATUS,PH.DISPATCHMODE HAVING PH.CREATEDDATE=MAX(PH1.CREATEDDATE) 
            )  
            SELECT DWB.BILL_CUSTOMER_CODE ,BILL.CUSTOMER_NAME,DWB.BillBrn[BILL_BRANCH],CAST(CNOR.CUSTOMER_CODE AS VARCHAR)+' - '+CNOR.CUSTOMER_NAME CONSIGNOR,CAST(CNEE.CUSTOMER_CODE AS VARCHAR)+' - '+CNEE.CUSTOMER_NAME CONSIGNEE,DWB.DWBNO  
            ,FORMAT(DWB.DWB_DATE,'dd-MMM-yyyy') DWB_DATE,DWB.ORIGIN,DWB.DESTINATION,DWB.PRODUCT_CODE,DWB.PAYMENT_TYPE,DWB.TOTAL_PCS,DWB.CHARGABLE_WEIGHT 
            ,CASE WHEN DATEDIFF(DD,ISNULL(DWB.DELIVERY_TIME,DWB.DWB_DATE),GETDATE())<=15 THEN DWB.TOTAL_CHARGE ELSE 0 END  [0 TO 15 AMT]  
            ,CASE WHEN DATEDIFF(DD,ISNULL(DWB.DELIVERY_TIME,DWB.DWB_DATE),GETDATE())>15 AND DATEDIFF(DD,ISNULL(DWB.DELIVERY_TIME,DWB.DWB_DATE),GETDATE())<=30 THEN DWB.TOTAL_CHARGE ELSE 0 END  [15 TO 30 AMT]  
            ,CASE WHEN DATEDIFF(DD,ISNULL(DWB.DELIVERY_TIME,DWB.DWB_DATE),GETDATE())>30 AND DATEDIFF(DD,ISNULL(DWB.DELIVERY_TIME,DWB.DWB_DATE),GETDATE())<=60 THEN DWB.TOTAL_CHARGE ELSE 0 END  [31 TO 60 AMT] 
            ,CASE WHEN DATEDIFF(DD,ISNULL(DWB.DELIVERY_TIME,DWB.DWB_DATE),GETDATE())>60 THEN DWB.TOTAL_CHARGE ELSE 0 END  [> 60 AMT]   ,CASE WHEN DWB.DELIVERY_TIME IS NOT NULL THEN 'Delivered' ELSE LOC.STATUS END [Status],  
            CONVERT(VARCHAR,DWB.DELIVERY_TIME,106) DELIVERY_DATE,POD.POD_DISPATCH_DATE,POD.DISPATCHMODE,POD.POD_RECV_DATE,POD.POD_RECV_BRANCH,POD.STATUS,DWB.DELIVERY_BRN
            ,CASE WHEN DWB.DELIVERY_TIME IS NOT NULL THEN 'Delivered' ELSE 'UN-Delivered' END DELIVERY_STATUS
            FROM DWB_DATA DWB WITH(NOLOCK)
            JOIN CUSTOMER BILL WITH(NOLOCK) ON (DWB.BILL_CUSTOMER_CODE=BILL.CUSTOMER_CODE) 
            JOIN CUSTOMER CNOR WITH(NOLOCK) ON (DWB.SHIPPER_CODE=CNOR.CUSTOMER_CODE) 
            JOIN CUSTOMER CNEE WITH(NOLOCK) ON (DWB.CONSIGNEE_CODE=CNEE.CUSTOMER_CODE) 
            LEFT JOIN LOC ON (DWB.DWBNO=LOC.DWBNO)  
            LEFT JOIN POD ON (DWB.DWBNO=POD.DOCKETNO)  
            LEFT JOIN BILLDETAIL BD WITH(NOLOCK) ON (DWB.DWBNO=BD.DWBNO AND BD.INVOICE_TYPE<>'C')  
            WHERE     
            DWB.PAYMENT_TYPE IN('TBB','BOD') and BD.DWBNO IS NULL {monthFilter}";
        }
    }
}
