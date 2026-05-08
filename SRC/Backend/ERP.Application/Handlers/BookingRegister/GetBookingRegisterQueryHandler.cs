using MediatR;
using Microsoft.Extensions.Configuration;
using ERP.Infrastructure.Data;
using ERP.Application.Queries.BookingRegister;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace ERP.Application.Handlers.BookingRegister
{
    public class GetBookingRegisterQueryHandler
        : IRequestHandler<GetBookingRegisterQuery, DataTable>
    {
        private readonly IConfiguration _configuration;

        public GetBookingRegisterQueryHandler(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<DataTable> Handle(
            GetBookingRegisterQuery request,
            CancellationToken cancellationToken)
        {
            string where = "";

            if (!string.IsNullOrEmpty(request.selectionColumn)
                && !string.IsNullOrEmpty(request.selectionValue))
            {
                where = " and DWB." + request.selectionColumn +
                        "='" + request.selectionValue + "' ";
            }


            string sql = @";WITH CHRG AS 
            (
            SELECT DWBNO, freight, DWB, fov, fod, Collection, hamali, Delivery, misc, [Ess Chg], other,[AWB Chg]
            FROM (SELECT DWBNO, ChargeType, ChargeAmount FROM DWBChargesDetails ) AS SourceTable 
            PIVOT ( sum(ChargeAmount) 
            FOR ChargeType IN([Freight], [DWB], [fov], [fod], [Collection],[hamali],[Delivery],[misc],[Ess Chg],[other],[AWB Chg])
            ) AS PivotTable)
            ,DWB AS 
            (
            SELECT DWB.DWBNO,FORMAT(DWB.DWB_DATE,'dd-MMM-yyyy') DWB_DATE, ORGN.BRANCH_CODE [Origin],
            DEST.BRANCH_CODE [Destination],DWB.PAYMENT_TYPE BASIS,
            CNOR.CUSTOMER_CODE [C/Nor Code],CNOR.CUSTOMER_NAME [C/Nor Name],
            CNEE.CUSTOMER_CODE [C/Nee Code],CNee.CUSTOMER_NAME [C/Nee Name],
            BILL.CUSTOMER_CODE [Bill Code],BILL.CUSTOMER_NAME [Bill Name],
            BILL.BRANCH [Bill Branch],
            DWB.PRODUCT_CODE [Mode],DWB.ACTUALWEIGHT AS [Act Wt.],
            DWB.CHARGABLE_WEIGHT [Ch. Wt.],DWB.TOTAL_PCS [Pkg],
            DWB.rate [Rate],DWB.TOTAL_CHARGE [Freight]
            ,HDR.GROUPINVNUMBER [Bill No],
            FORMAT(HDR.INVOICEDATE,'dd-MMM-yyyy') [Bill Date],
            FORMAT(HDR.Submission_Date,'dd-MMM-yyyy') Submission_Date,
            DWB.DELIVERY_BRN,convert(varchar,ACTUAL_BUILTY_DATE,106) as ACTUAL_BUILTY_DATE,
            DWB.DELIVERY_TIME,
            CASE WHEN ISNULL(CONVERT(VARCHAR, HDR.TOTALAMOUNT), '') = '' 
                 THEN 0 ELSE HDR.TOTALAMOUNT END totalamount,
            BILL.CONTROLLING_BRANCH, BILL.BRANCH 
            FROM DWB_DATA DWB WITH(NOLOCK)
            JOIN BRANCH_MASTER ORGN WITH(NOLOCK) ON (DWB.ORIGIN=ORGN.BRANCH_CODE)
            JOIN BRANCH_MASTER DEST WITH(NOLOCK) ON (DWB.DESTINATION=DEST.BRANCH_CODE)
            JOIN CUSTOMER CNOR WITH(NOLOCK) ON (DWB.SHIPPER_CODE=CNOR.CUSTOMER_CODE)
            JOIN CUSTOMER CNEE WITH(NOLOCK) ON (DWB.CONSIGNEE_CODE=CNEE.CUSTOMER_CODE)
            JOIN CUSTOMER BILL WITH(NOLOCK) ON (DWB.BILL_CUSTOMER_CODE=BILL.CUSTOMER_CODE)
            LEFT JOIN BILLDETAIL DTL WITH(NOLOCK) ON (DWB.DWBNO=DTL.DWBNO AND DTL.INVOICE_TYPE='R')
            LEFT JOIN BILLHEADER HDR WITH(NOLOCK) ON (DTL.GROUPINVNUMBER=HDR.GROUPINVNUMBER 
                AND HDR.INVOICE_TYPE=DTL.INVOICE_TYPE AND HDR.INVOICEDATE=DTL.INVOICEDATE)
            WHERE CAST(DWB.DWB_DATE AS DATE) 
            BETWEEN '" + request.fromDate + @"' AND '" + request.toDate + @"' " + where + @"
            )
            SELECT * FROM DWB
            ORDER BY 1";

            classTransConnection strConnection =
                new classTransConnection(_configuration);

            DataSet ds = strConnection.getDataSet(sql);
            DataTable dt = new DataTable();

            if (ds.Tables.Count > 0)
            {
                dt = ds.Tables[0];
            }

            return dt;
        }
    }
}
