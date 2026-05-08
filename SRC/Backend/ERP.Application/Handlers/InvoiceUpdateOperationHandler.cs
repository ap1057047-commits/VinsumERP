using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace ERP.Application.Handlers
{
    public class InvoiceUpdateOperationHandler : IRequestHandler<InvoiceUpdateOperationQueries, List<DocketDetailsForInvUpdateResponse>>,
         IRequestHandler<InvoiceUpdateOperationCommand, CommonResponse>
    {


        private readonly ERPContext _context;

        public InvoiceUpdateOperationHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<DocketDetailsForInvUpdateResponse>> Handle(InvoiceUpdateOperationQueries request, CancellationToken cancellationToken)
        {
            try
            {


                const string sql = @"
            SELECT  
                dwbno, 
                InvoiceNo, 
                FORMAT(Date,'dd-MMM-yyyy') AS InvoiceDate,
                ewaybillno AS EwayBillNumber, 
                FORMAT(ewaybillDate,'dd-MMM-yyyy') AS EwayBillDate,
                Value, 
                ConsignorPartNo, 
                ConsigneePartNo, 
                ItemSkuID, 
                ItemQty, 
                PalletID, 
                PalletQty 
            FROM DWBItemDetails 
            WHERE dwbno = @DwbNo";

                return await _context.Database.SqlQueryRaw<DocketDetailsForInvUpdateResponse>(sql, new SqlParameter("@DwbNo", request.request.DocketNumber))
                  .ToListAsync(cancellationToken);


            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<CommonResponse> Handle(InvoiceUpdateOperationCommand request, CancellationToken cancellationToken)
        {
            CommonResponse response = new CommonResponse();

            try
            {
                response = await ValidateData(request.request);
                if (!response.IsSuccess)
                {
                    return response;
                }



                DataTable dtItems = new DataTable();
                dtItems.Columns.Add("HdnInvoiceNo");
                dtItems.Columns.Add("InvoiceNo");
                dtItems.Columns.Add("InvoiceDate");
                dtItems.Columns.Add("InvoiceValue", typeof(decimal));
                dtItems.Columns.Add("ConsignorPartNo");
                dtItems.Columns.Add("ConsigneePartNo");
                dtItems.Columns.Add("ItemSkuID");
                dtItems.Columns.Add("ItemQty", typeof(int));
                dtItems.Columns.Add("PalletID");
                dtItems.Columns.Add("PalletQty", typeof(int));
                dtItems.Columns.Add("EwayBillNo");
                dtItems.Columns.Add("EwayBillDate");
                dtItems.Columns.Add("SrNo", typeof(int));

                int srno = 1;
                foreach (InvoiceDetail invoiceDetail in request.request.InvoiceDetails)
                {
                    // If valid, add row to DataTable
                    dtItems.Rows.Add(
                       invoiceDetail.HiddenInvoiceNo,
                      invoiceDetail.InvoiceNo,
                    invoiceDetail.InvoiceDate,
                       invoiceDetail.InvoiceValue,
                        invoiceDetail.ConsignorPartNo,
                        invoiceDetail.ConsigneePartNo,
                        invoiceDetail.ItemSkuId,
                       invoiceDetail.Quantity,
                        invoiceDetail.PalletId,
                        invoiceDetail.PalletQty,
                        invoiceDetail.EwayBillNo,
                        invoiceDetail.EwayBillDate,
                        srno
                    );
                    srno++;
                }

                using (var conn = _context.Database.GetDbConnection())
                {
                    var cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "usp_SaveinvoiceDetails_Batch";


                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add(new SqlParameter("@DwbNo", request.request.DocketNumber));

                    cmd.Parameters.Add(new SqlParameter("@UserCode", request.request.UserId));

                    var tvpParam = new SqlParameter("@ItemTable", dtItems);
                    tvpParam.SqlDbType = SqlDbType.Structured;
                    tvpParam.TypeName = "dbo.DWBItemTableType";
                    cmd.Parameters.Add(tvpParam);
                    await conn.OpenAsync(cancellationToken);

                    cmd.ExecuteNonQuery();

                }
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ex.Message.ToString();
            }

            return response;
        }


        private async Task<CommonResponse> ValidateData(UpdateInvoiceDetailRequest data)
        {
            CommonResponse response = new CommonResponse();
            if (data.DocketNumber.ToString().Length < 7)
            {
                response.Message = "Validation : Invalid Docket No !";
                response.IsSuccess = false;
                return response;
            }

            var duplicateEwayno = data.InvoiceDetails.GroupBy(x => x.EwayBillNo)
                  .Where(g => g.Count() > 1)
                          .Select(g => g.Key)
                          .ToList();

            if (duplicateEwayno.Count > 0)
            {
                response.Message = "Validation : Same EwayBill Number Not Allowed !";
                response.IsSuccess = false;
                return response;
            }

            foreach (InvoiceDetail invoiceDetail in data.InvoiceDetails)
            {

                if (string.IsNullOrEmpty(invoiceDetail.InvoiceNo))
                {

                    response.Message = "Validation: Invalid Invoice No. !";
                    response.IsSuccess = false;
                    return response;
                }
                if (!string.IsNullOrEmpty(invoiceDetail.InvoiceNo))
                {
                    if (string.IsNullOrEmpty(invoiceDetail.InvoiceDate))
                    {

                        response.Message = "Validation: Invalid Invoice Date !";
                        response.IsSuccess = false;
                        return response;
                    }
                    if (string.IsNullOrEmpty(invoiceDetail.InvoiceDate)) //txtInvoiceValue.Text.Trim() == "")
                    {
                        response.Message = "Validation: Invalid Invoice Value !";
                        response.IsSuccess = false;
                        return response;
                    }
                    if (invoiceDetail.InvoiceValue == 0)
                    {
                        response.Message = "Validation: Invalid Invoice Value !";
                        response.IsSuccess = false;
                        return response;
                    }

                    if (invoiceDetail.InvoiceValue >= 50000)
                    {
                        if (string.IsNullOrEmpty(invoiceDetail.EwayBillNo))
                        {
                            response.Message = "Validation : Please Enter EwayBill No !";
                            response.IsSuccess = false;
                            return response;
                        }
                    }
                    if (string.IsNullOrEmpty(invoiceDetail.Quantity.ToString()) || invoiceDetail.Quantity == 0) //txtQty.Text.Trim() == "")
                    {
                        response.Message = "Validation: Invalid Item Quantity !";
                        response.IsSuccess = false;
                        return response;
                    }


                }

            }

            response.IsSuccess = true;

            return response;

        }



    }
}