using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

public class GetBillFlowActionListQueryHandler
    : IRequestHandler<GetBillFlowActionListQuery, List<BillFlowActionListDto>>
{
    private readonly classTransConnection _tran;

    public GetBillFlowActionListQueryHandler(IConfiguration configuration)
    {
        _tran = new classTransConnection(configuration);
    }

    public Task<List<BillFlowActionListDto>> Handle(
        GetBillFlowActionListQuery request,
        CancellationToken cancellationToken)
    {
        List<BillFlowActionListDto> result = new();

        _tran.TransactionBegin();

        SqlDataReader sdr = _tran.getDataReaderTrans(
            @"SELECT DISTINCT BH.GROUPINVNUMBER AS INVOICE_NO,
                     CONVERT(VARCHAR,BH.INVOICEDATE,106) INVOICE_DATE,
                     CAST(BH.CUSTOMERCODE AS VARCHAR)+'>'+BH.CUSTOMERNAME AS CUSTOMER_NAME,
                     BH.TOTALAMOUNT TOTAL_AMOUNT,
                     BF.FLOW_ACTION_TAKEN,
                     CONVERT(VARCHAR,BF.ACTION_DATE,106) ACTION_DATE,
                     CONVERT(VARCHAR,BF.NEW_FLOW_DATE,106) NEW_FLOW_DATE,
                     CAST(BF.REMARKS AS VARCHAR(MAX)) AS REMARKS,
                     BF.CREATED_ON,
                     BF.STATUS
              FROM BILLHEADER BH
              LEFT JOIN Bill_FlowActions BF
                ON (BH.GROUPINVNUMBER=BF.GROUPINVNUMBER)
              JOIN MST_PKG_CUSTOMER C
                ON (C.CUSTOMER_CODE = BH.CUSTOMERCODE)
              JOIN BILLDETAIL BD
                ON (BD.GroupInvNumber = BH.GroupInvNumber)
              WHERE BH.INVOICE_TYPE = 'R'
                AND BD.DWBNO IN (
                    SELECT DWBNO
                    FROM DWB_DATA DD
                    WHERE DD.BILL_CUSTOMER_CODE = C.CUSTOMER_CODE
                      AND DD.PRODUCT_CODE = 'PKG'
                      AND DD.P_SERVICE_TYPE = 'ISSUE'
                      AND DD.P_SERVICE = 'Packaging'
                )
                AND BH.INVOICEDATE BETWEEN '" + request.FromDate + @"'
                                        AND '" + request.ToDate + @"'
                AND C.ISACTIVE = 'Y'
                AND C.PAN_NUMBER <> 'AASCA2569B'
              ORDER BY 2");

        while (sdr.Read())
        {
            result.Add(new BillFlowActionListDto
            {
                INVOICE_NO = sdr["INVOICE_NO"].ToString(),
                INVOICE_DATE = sdr["INVOICE_DATE"].ToString(),
                CUSTOMER_NAME = sdr["CUSTOMER_NAME"].ToString(),
                TOTAL_AMOUNT = decimal.Parse(sdr["TOTAL_AMOUNT"].ToString()),
                FLOW_ACTION_TAKEN = sdr["FLOW_ACTION_TAKEN"].ToString(),
                ACTION_DATE = sdr["ACTION_DATE"].ToString(),
                NEW_FLOW_DATE = sdr["NEW_FLOW_DATE"].ToString(),
                REMARKS = sdr["REMARKS"].ToString(),
                CREATED_ON = sdr["CREATED_ON"].ToString(),
                STATUS = sdr["STATUS"].ToString()
            });
        }

        sdr.Close();
        _tran.Transaction_Commit();
        _tran.ConnectionClose();

        return Task.FromResult(result);
    }
}
