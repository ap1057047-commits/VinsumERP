using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;

public class GetBillPrintHeaderQueryHandler 
    : IRequestHandler<GetBillPrintHeaderQuery, BillPrintHeaderDto>
{
    private readonly classTransConnection _tran;

    public GetBillPrintHeaderQueryHandler(IConfiguration configuration)
    {
        _tran = new classTransConnection(configuration);
    }

    public Task<BillPrintHeaderDto> Handle(
        GetBillPrintHeaderQuery request,
        CancellationToken cancellationToken)
    {
        BillPrintHeaderDto result = null;

        _tran.TransactionBegin();

        SqlDataReader sdr = _tran.getDataReaderTrans(
            @"SELECT case when CreatedBy='OLD ERP BILL' then branchinvnumber else GROUPINVNUMBER end as billno,
                     BILLHEADER.BRANCH,
                     convert(varchar, INVOICEDATE,106) as INVOICEDATE,
                     CUSTOMERCODE,
                     CUSTOMERNAME,
                     convert(int,BILLAMOUNT) as BILLAMOUNT,
                     convert(int,TOTALAMOUNT) as TOTALAMOUNT,
                     address,
                     city,
                     isnull(tax1,0) as stax,
                     isnull(tax2,0) as kktax,
                     isnull(tax3,0) as sbtax,
                     GROUPINVNUMBER
              FROM BILLHEADER 
              left join customer on (BILLHEADER.CUSTOMERCODE=customer.CUSTOMER_CODE)
              where Invoice_Type='R' 
                and (GroupInvNumber like '1718%' or GroupInvNumber < 1700000000) 
                and (GROUPINVNUMBER='" + request.BillNo + @"' 
                     or (BranchInvNumber='" + request.BillNo + @"' 
                         and CreatedBy='OLD ERP BILL'))");

        if (sdr.Read())
        {
            result = new BillPrintHeaderDto
            {
                billno = sdr["billno"].ToString(),
                BRANCH = sdr["BRANCH"].ToString(),
                INVOICEDATE = sdr["INVOICEDATE"].ToString(),
                CUSTOMERCODE = sdr["CUSTOMERCODE"].ToString(),
                CUSTOMERNAME = sdr["CUSTOMERNAME"].ToString(),
                BILLAMOUNT = int.Parse(sdr["BILLAMOUNT"].ToString()),
                TOTALAMOUNT = int.Parse(sdr["TOTALAMOUNT"].ToString()),
                address = sdr["address"].ToString(),
                city = sdr["city"].ToString(),
                stax = decimal.Parse(sdr["stax"].ToString()),
                kktax = decimal.Parse(sdr["kktax"].ToString()),
                sbtax = decimal.Parse(sdr["sbtax"].ToString()),
                GROUPINVNUMBER = sdr["GROUPINVNUMBER"].ToString()
            };
        }

        sdr.Close();
        _tran.Transaction_Commit();
        _tran.ConnectionClose();

        return Task.FromResult(result);
    }
}
