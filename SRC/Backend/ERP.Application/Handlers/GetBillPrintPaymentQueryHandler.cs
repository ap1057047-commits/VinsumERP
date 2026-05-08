using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

public class GetBillPrintPaymentQueryHandler
    : IRequestHandler<GetBillPrintPaymentQuery, List<BillPrintPaymentDto>>
{
    private readonly classTransConnection _tran;

    public GetBillPrintPaymentQueryHandler(IConfiguration configuration)
    {
        _tran = new classTransConnection(configuration);
    }

    public Task<List<BillPrintPaymentDto>> Handle(
        GetBillPrintPaymentQuery request,
        CancellationToken cancellationToken)
    {
        List<BillPrintPaymentDto> result = new();

        _tran.TransactionBegin();

        SqlDataReader sdr = _tran.getDataReaderTrans(
            @"SELECT BranchCode as 'MR Branch',
                     MR_No as 'MR No.',
                     convert(varchar,MR_Date,106) as 'MR Date',
                     convert(varchar,AdjustmentDate,106) as 'Adjustment Date',
                     InvoiceAmount as 'Invoice Amount',
                     AdjustedAmount as 'Adjustment Amount',
                     TotalDeduction as 'Total Deduction',
                     FGTH.DOC_NO as 'VCH No.',
                     CONVERT(VARCHAR, FGTH.DOC_DATE,106) as 'VCH Date'
              FROM PaymentAdjustment
              LEFT OUTER JOIN FIN_GL_TRANS_HEADERS FGTH
                ON BranchCode=FGTH.BRANCH_CODE
               AND CONVERT(VARCHAR,MR_No)=FGTH.DOC_REF
               AND MR_Date=FGTH.DOC_DATE
               AND FGTH.DOC_TYPE='MR'
              where GroupInvNumber='" + request.GroupInvNumber + @"'");

        while (sdr.Read())
        {
            result.Add(new BillPrintPaymentDto
            {
                MR_Branch = sdr["MR Branch"].ToString(),
                MR_No_ = sdr["MR No."].ToString(),
                MR_Date = sdr["MR Date"].ToString(),
                Adjustment_Date = sdr["Adjustment Date"].ToString(),
                Invoice_Amount = decimal.Parse(sdr["Invoice Amount"].ToString()),
                Adjustment_Amount = decimal.Parse(sdr["Adjustment Amount"].ToString()),
                Total_Deduction = decimal.Parse(sdr["Total Deduction"].ToString()),
                VCH_No_ = sdr["VCH No."].ToString(),
                VCH_Date = sdr["VCH Date"].ToString()
            });
        }

        sdr.Close();
        _tran.Transaction_Commit();
        _tran.ConnectionClose();

        return Task.FromResult(result);
    }
}
