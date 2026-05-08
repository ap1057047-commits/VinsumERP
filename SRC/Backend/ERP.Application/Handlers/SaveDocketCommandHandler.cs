using DocumentFormat.OpenXml.InkML;
using ERP.Application.Commands;
using ERP.Application.DTOs;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class SaveDocketCommandHandler : IRequestHandler<SaveDocketCommand, SaveDocketResponse>
    {
        private readonly ERPContext _dbContext;

        public SaveDocketCommandHandler(ERPContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<SaveDocketResponse> Handle(SaveDocketCommand request, CancellationToken cancellationToken)
        {
            int dwbId = 0;
            string finalDocketNo = request.DocketNo;

            if (request.LrType == "Offline")
            {
                string offlineQuery = $@"
                    SELECT UID from Stationary_Dtl 
                    WHERE LrNumber='{request.DocketNo}'";

                var dr = await _dbContext.Database
                    .SqlQueryRaw<int?>(offlineQuery)
                    .FirstOrDefaultAsync(cancellationToken);

                if (dr != null)
                {
                    dwbId = dr.Value;
                }
                else
                {
                    return new SaveDocketResponse
                    {
                        IsSuccess = false,
                        Message = "Validation : Offline Docket number not found in stationary stock."
                    };
                }
            }
            else if (request.LrType == "Online")
            {
                string onlineQuery = $@"
                    SELECT MAX(dwbid)+1 AS UID from cm_stat_dtl 
                    WHERE branch_code='{request.BookingBranchCode}'";

                var drOnline = await _dbContext.Database
                    .SqlQueryRaw<int?>(onlineQuery)
                    .FirstOrDefaultAsync(cancellationToken);

                if (drOnline != null)
                {
                    dwbId = drOnline.Value;
                    finalDocketNo = drOnline.Value.ToString();
                }
                else
                {
                    return new SaveDocketResponse
                    {
                        IsSuccess = false,
                        Message = "Validation : Failed to generate new online docket ID. Check cm_stat_dtl."
                    };
                }
            }

            // Update the command's DocketNo field with the final (potentially generated) number
            request.DocketNo = finalDocketNo;


            string checkExistQuery = $@"
                SELECT COUNT(DWBNO) AS DwbCount 
                FROM dwb_data 
                WHERE dwbno='{request.DocketNo}'";

            var existResult = await _dbContext.Database
                .SqlQueryRaw<int>(checkExistQuery)
                .ToListAsync(cancellationToken);

            if (existResult.Any() && existResult.First() > 0)
            {
                return new SaveDocketResponse
                {
                    IsSuccess = false,
                    Message = "Validation : This Docket is already Entered !"
                };
            }

            // 1. UPDATE IndentRequest
            if (!string.IsNullOrWhiteSpace(request.ReferenceNo))
            {
                string indentUpdateSql = $@"
                    update IndentRequest set dkt_no='{request.DocketNo}' 
                    where indentnumber='{request.ReferenceNo}'";

                await _dbContext.Database.ExecuteSqlRawAsync(indentUpdateSql, cancellationToken);
            }

            // 2. INSERT into DWB_DATA (Master Docket Table)
            string dwbInsertSql = $@"
                insert into DWB_DATA(DWBID,DWBNO,DWB_DATE,ORIGIN,
                DESTINATION,DELIVERYAREA,ODA_LOCATION,BILL_CUSTOMER_CODE,
                SHIPPER_CODE,CONSIGNEE_CODE,PRODUCT_CODE,SERVICE_TYPE,
                TOTAL_PCS,ACTUALWEIGHT,CFT_WEIGHT,CHARGABLE_WEIGHT,
                PAYMENT_TYPE,Pin_Code, DelieveryType,Remarks,
                PurmitNo ,Cod,CONTENT,Packing,
                Material,DELETED,PICKUP_TIME,TOTAL_DECLARED_VALUE,
                CREATED_BY,CREATE_DATE,servicemode,BillBrn,PICKUP_DATE,
                P_SERVICE,P_SERVICE_TYPE,RETURN_CUSTOMER_CODE,OTHER_TRANSPORT,
                OTHER_LRNO,SPECIAL_INSTRUCTION,KIT_QTY,ACTUAL_BUILTY_DATE,indent_no)
                values('{dwbId}', '{request.DocketNo}','{request.BookingDate}','{request.BookingBranchCode}', 
                '{request.DeliveryBranchCode}','{request.DeliveryArea}','{request.ODAStatus}','{request.BillingCustomerCode}', 
                '{request.ConsignorCode}', '{request.ConsigneeCode}','{request.ServiceModeCode}','{request.ServiceTypeCode}',
                '{request.TotalPackages}','{request.TotalActualWeight}','0','{request.TotalChargeWeight}',
                '{request.PaymentBasisCode}', '{request.PinCode}','{request.DeliveryType}','{request.Remarks}',
                '','0','','{request.PackingCode}',
                '','N','','0',
                '{request.UserId}',getdate(),'{request.ServiceTypeCode}','{request.BookingBranchCode}',
                '{request.BookingDate}','{request.TransportationMode}','','','','',
                '{request.TotalPackages}','{request.BookingDate}','{request.ReferenceNo}')";

            await _dbContext.Database.ExecuteSqlRawAsync(dwbInsertSql, cancellationToken);

            // 3. Conditional Stationary/ID Tracking Updates
            if (request.LrType == "Offline")
            {
                // Move Stationary Dtl to History and mark as used
                string historyInsertSql = $@"
                INSERT INTO Stationary_Dtl_History SELECT * FROM Stationary_Dtl where LrNumber='{request.DocketNo}'";
                await _dbContext.Database.ExecuteSqlRawAsync(historyInsertSql, cancellationToken);

                string stationaryUpdateSql = $@"
                update Stationary_Dtl set Modified_Data=getdate(), Modify_By='{request.UserId}', IsActive='N',UsedDate=GETDATE() 
                where LrNumber='{request.DocketNo}'";
                await _dbContext.Database.ExecuteSqlRawAsync(stationaryUpdateSql, cancellationToken);
            }
            else if (request.LrType == "Online")
            {
                // Update the next sequential ID counter in the central table
                string cmStatUpdateSql = $@"
                update cm_stat_dtl set dwbid='{request.DocketNo}',last_upd_date=getdate() 
                where branch_code='{request.BookingBranchCode}'"; // Using DocketNo (which is the new dwbid value)
                await _dbContext.Database.ExecuteSqlRawAsync(cmStatUpdateSql, cancellationToken);
            }

            // 4. INSERT into HubStock (Initial stock entry at booking location)
            string hubStockInsertSql = $@"
                insert into HubStock(Location,Stock_Type,Dwbno,In_Date,In_Time,Entry_By,
                Entry_On,BookedPcs, BookedWeight,Created_By,Created_On,CLN_Exists_Flag) 
                values('{request.BookingBranchCode}','B','{request.DocketNo}','{request.BookingDate}',GETDATE() ,'{request.UserId}',
                getdate(),'{request.TotalPackages}','{request.TotalActualWeight}','{request.UserId}',getdate(),'N')";

            await _dbContext.Database.ExecuteSqlRawAsync(hubStockInsertSql, cancellationToken);

            foreach (var item in request.InvoiceDetails)
            {
                if (!string.IsNullOrWhiteSpace(item.InvoiceNo) &&
                    !string.IsNullOrWhiteSpace(item.Date) &&
                    !string.IsNullOrWhiteSpace(item.Value) &&
                    !string.IsNullOrWhiteSpace(item.Qty))
                {
                    string ewaybSql = string.IsNullOrWhiteSpace(item.EWayBillDate)
                        ? "null"
                        : $"'{item.EWayBillDate}'";

                    string itemInsertSql = $@"
                        insert into DWBItemDetails(DWBID,Dwbno,InvoiceNo,Date,Value,
                        ConsignorPartNo,ConsigneePartNo,ItemQty,ItemSkuID,PalletID,
                        Palletqty,ewaybillno,CreateDate,Created_By,ewaybilldate,ASNNUMBER) 
                        values('{dwbId}','{request.DocketNo}','{item.InvoiceNo}','{item.Date}','{item.Value}',
                        '{item.ConsignorPartNo}','{item.ConsigneePartNo}','{item.Qty}','{item.ItemSkuId}','{item.PalletId}',
                        '{item.PalletQty}','{item.EWayBill}',getdate(),'{request.UserId}',{ewaybSql},'{item.AsnNumber}')";

                    await _dbContext.Database.ExecuteSqlRawAsync(itemInsertSql, cancellationToken);
                }
            }

            foreach (var item in request.CftDetails)
            {
                if (!string.IsNullOrWhiteSpace(item.Height) &&
                    !string.IsNullOrWhiteSpace(item.Length) &&
                    !string.IsNullOrWhiteSpace(item.Breath) &&
                    !string.IsNullOrWhiteSpace(item.CftAmount) &&
                    !string.IsNullOrWhiteSpace(item.Packages) &&
                    !string.IsNullOrWhiteSpace(item.CftWeight))
                {
                    if (int.TryParse(item.Height, out int height) && height != 0 &&
                        int.TryParse(item.Length, out int length) && length != 0 &&
                        int.TryParse(item.Breath, out int breath) && breath != 0 &&
                        int.TryParse(item.Packages, out int packages) && packages != 0)
                    {
                        string cftInsertSql = $@"
                            INSERT INTO DWBCFTdetail (DWBID,DWBNO,Height,Length,Breath,
                            CFT,PCS,CFTwt,IsActive,CreatedBy,CreatedDate)
                            VALUES('{dwbId}','{request.DocketNo}','{item.Height}','{item.Length}','{item.Breath}',
                            '{item.CftAmount}','{item.Packages}','{item.CftWeight}','Y','{request.UserId}',getdate())";

                        // Execute the insert for the line item
                        await _dbContext.Database.ExecuteSqlRawAsync(cftInsertSql, cancellationToken);
                    }
                }
            }

            foreach (var item in request.ProductDetails)
            {
                if (!string.IsNullOrWhiteSpace(item.ProductType) &&
                    !string.IsNullOrWhiteSpace(item.KitId) &&
                    !string.IsNullOrWhiteSpace(item.Quantity))
                {
                    string kitIdBase = item.KitId.Contains("-")
                        ? item.KitId.Split('-')[0].Trim()
                        : item.KitId;

                    string productInsertSql = $@"
                        insert into DWBPRODUCTDETAIL(DWBNO,PRODUCT_TYPE,KIT_ID,QUANTITY,REMARKS,MASTER_KIT_ID,FLOW_ID,KIT_QTY,SHORT,EXTRA) 
                        values('{request.DocketNo}','{item.ProductType}','{kitIdBase}','{item.Quantity}','{item.Remarks}','{item.MasterKitId}',
                        '{item.FlowId}','{item.KitQuantity}','{item.Short}','{item.Extra}')";

                    await _dbContext.Database.ExecuteSqlRawAsync(productInsertSql, cancellationToken);
                }
            }

            string storedProcCallSql = "EXEC FREIGHTAUTOUPDATE_NEW @Dwbno, @frombrn, @tobrn, @billcustcode, @bookcustcode, @delcustcode, @wight, @pkgs, @pcs, @Invoiceval, @mode, @packingtype, @userID, @packing";

            var parameters = new[]
                {
                    new SqlParameter("@Dwbno", SqlDbType.Int) { Value = int.Parse(request.DocketNo) },

                    new SqlParameter("@frombrn", SqlDbType.VarChar) { Value = request.BookingBranchCode },

                    new SqlParameter("@tobrn", SqlDbType.VarChar) { Value = request.DeliveryBranchCode },

                    new SqlParameter("@billcustcode", SqlDbType.Int) { Value = int.Parse(request.BillingCustomerCode) },

                    new SqlParameter("@bookcustcode", SqlDbType.Int) { Value = int.Parse(request.ConsignorCode) },

                    new SqlParameter("@delcustcode", SqlDbType.Int) { Value = int.Parse(request.ConsigneeCode) },

                    new SqlParameter("@wight", SqlDbType.Int) { Value = int.Parse(request.TotalChargeWeight) },

                    new SqlParameter("@pkgs", SqlDbType.Float) { Value = double.Parse(request.TotalPackages) },

                    new SqlParameter("@pcs", SqlDbType.Float) { Value = double.Parse(request.TotalPackages) },

                    new SqlParameter("@Invoiceval", SqlDbType.Int) { Value = int.Parse(request.TotalDeclaredValue) },

                    new SqlParameter("@mode", SqlDbType.VarChar) { Value = request.ServiceModeCode },

                    new SqlParameter("@packingtype", SqlDbType.VarChar) { Value = request.PackingCode },

                    new SqlParameter("@userID", SqlDbType.VarChar) { Value = request.UserId },

                    new SqlParameter("@packing", SqlDbType.VarChar) { Value = request.PackingCode }
                };

            await _dbContext.Database.ExecuteSqlRawAsync(storedProcCallSql, parameters, cancellationToken);

            // Return the success response to the API controller
            return new SaveDocketResponse
            {
                IsSuccess = true,
                Message = $"DWB Number: {request.DocketNo} Generated Successfully!",
                GeneratedDocketNo = request.DocketNo
            };
        }
    }
}
