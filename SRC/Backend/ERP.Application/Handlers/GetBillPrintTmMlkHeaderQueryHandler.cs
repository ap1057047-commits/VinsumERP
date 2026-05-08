using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.Extensions.Configuration;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class GetBillPrintTmMlkHeaderQueryHandler
        : IRequestHandler<GetBillPrintTmMlkHeaderQuery, BillPrintTmMlkHeaderDto>
    {
        private readonly classTransConnection _tran;

        public GetBillPrintTmMlkHeaderQueryHandler(IConfiguration configuration)
        {
            _tran = new classTransConnection(configuration);
        }

        public Task<BillPrintTmMlkHeaderDto> Handle(
            GetBillPrintTmMlkHeaderQuery request,
            CancellationToken cancellationToken)
        {
            BillPrintTmMlkHeaderDto dto = null;

            _tran.TransactionBegin();

            var dr = _tran.getDataReaderTrans(
                @"SELECT BH.GROUPINVNUMBER,
                         CONVERT(VARCHAR,BH.INVOICEDATE,106) INVOICEDATE,
                         BH.CUSTOMERCODE,
                         BH.CUSTOMERNAME,
                         BH.CUSTOMER_GSTIN,
                         BH.BRANCH_GSTIN,
                         BH.SAC,
                         BM.BRANCH_ADDRESS,
                         CS.VendorCodeNew,
                         CS.ADDRESS,
                         STM.STATECODE,
                         STM.STATENO,
                         SM1.STATENO STATENO1,
                         SM1.STATECODE BRANCH_STATE_CODE,
                         BH.BILLAMOUNT,
                         BH.TAX1,
                         BH.TAX2,
                         BH.TAX3,
                         BH.TOTALAMOUNT,
                         CS.E_MAIL1,
                         BM.GSTIN BRANCH_GST,
                         ISNULL(BH.OriginBillAmount,BH.BILLAMOUNT) OriginBillAmount,
                         ISNULL(BH.DiscountAmount,0) DiscountAmount,
                         DEALING_PERSON1,
                         BH.CUSTOMERREF
                  FROM BILLHEADER BH
                  JOIN BRANCH_MASTER BM ON (BH.BRANCH=BM.BRANCH_CODE)
                  JOIN CITYMASTER CM1 ON (BM.BRANCH_CITY=CM1.CITYCODE)
                  JOIN STATEMASTER SM1 ON (CM1.STATECODE=SM1.STATECODE)
                  JOIN CUSTOMER CS ON(BH.CUSTOMERCODE=CS.CUSTOMER_CODE)
                  JOIN CITYMASTER CM ON (CS.CITY=CM.CITYCODE)
                  JOIN STATEMASTER STM ON(CM.STATECODE=STM.STATECODE)
                  WHERE BH.GROUPINVNUMBER='" + request.BillNo + @"'
                    AND BH.GROUPINVNUMBER NOT LIKE '1718%'
                    AND INVOICE_TYPE!='C'");

            if (dr.Read())
            {
                DateTime invDate = DateTime.ParseExact(
                    dr["INVOICEDATE"].ToString(),
                    "dd MMM yyyy",
                    CultureInfo.InvariantCulture);

                DateTime cutoffDate = new DateTime(2025, 9, 22);

                decimal tax1 = Convert.ToDecimal(dr["TAX1"]);
                decimal tax2 = Convert.ToDecimal(dr["TAX2"]);
                decimal tax3 = Convert.ToDecimal(dr["TAX3"]);

                dto = new BillPrintTmMlkHeaderDto
                {
                    InvoiceNumber = dr["GROUPINVNUMBER"].ToString(),
                    InvoiceDate = invDate.ToString("dd/MM/yyyy"),

                    CustomerCode = dr["CUSTOMERCODE"].ToString(),
                    CustomerName = dr["CUSTOMERNAME"].ToString(),
                    CustomerGSTIN = dr["CUSTOMER_GSTIN"].ToString(),
                    CustomerAddress = dr["ADDRESS"].ToString(),
                    CustomerEmail = dr["E_MAIL1"].ToString(),

                    VendorCode = dr["VendorCodeNew"].ToString(),
                    BranchAddress = dr["BRANCH_ADDRESS"].ToString(),
                    BranchGST = dr["BRANCH_GST"].ToString(),
                    BranchStateCode = dr["BRANCH_STATE_CODE"].ToString(),
                    BranchStateNumber = dr["STATENO1"].ToString(),

                    SAC = dr["SAC"].ToString(),

                    BillAmount = Convert.ToDecimal(dr["BILLAMOUNT"]),
                    OriginBillAmount = Convert.ToDecimal(dr["OriginBillAmount"]),
                    DiscountAmount = Convert.ToDecimal(dr["DiscountAmount"]),
                    TotalAmount = Convert.ToDecimal(dr["TOTALAMOUNT"]),

                    CGSTAmount = tax1,
                    SGSTAmount = tax2,
                    IGSTAmount = tax3,

                    CGSTPercent = invDate >= cutoffDate && tax1 > 0 ? "9%" : tax1 > 0 ? "6%" : "0%",
                    SGSTPercent = invDate >= cutoffDate && tax2 > 0 ? "9%" : tax2 > 0 ? "6%" : "0%",
                    IGSTPercent = invDate >= cutoffDate && tax3 > 0 ? "18%" : tax3 > 0 ? "12%" : "0%",

                    Department = "SPD,PVBU",
                    SESNumber = dr["CUSTOMERREF"].ToString(),
                    ContactPerson = dr["DEALING_PERSON1"].ToString()
                };

                dto.Location =
                    (dto.CustomerCode == "111866" || dto.CustomerCode == "114435")
                        ? "Pune,PVBU"
                        : "Sanand,PVBU";

                dto.AmountInWords =
                    NumberToWordsConverter.NumbersToWords(
                        System.Convert.ToInt64(System.Math.Truncate(dto.TotalAmount)));

                dto.TaxPayable =
                    (dto.CGSTAmount + dto.SGSTAmount + dto.IGSTAmount == 0 &&
                     (dto.SAC == "996791" || dto.SAC == "996511"))
                    ? "YES"
                    : "NO";
            }

            dr.Close();
            _tran.Transaction_Commit();
            _tran.ConnectionClose();

            return Task.FromResult(dto);
        }
    }
}
