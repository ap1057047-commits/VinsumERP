using Azure.Core;
using DocumentFormat.OpenXml.Office2016.Excel;
using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading;

namespace ERP.Application.Handlers
{
    public class PackagingChallanCommandHandler : IRequestHandler<PackagingChallanRequest, PackagingChallanResponse>
    {

        private readonly ERPContext _context;
        private readonly IConfiguration _configuration;

        public PackagingChallanCommandHandler(ERPContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }


        public async Task<PackagingChallanResponse> Handle(PackagingChallanRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var sql = @"SELECT CASE WHEN A.P_SERVICE_TYPE='ISSUE' THEN 'Issue' WHEN A.P_SERVICE_TYPE='COLLECTION' THEN 'Delivery' WHEN A.P_SERVICE_TYPE='TRANSFER' THEN 'Transfer' WHEN A.P_SERVICE_TYPE='RETURN' THEN 'Return' ELSE '' END  ChallanType ,
                CASE WHEN A.P_SERVICE_TYPE='ISSUE' THEN 'POI Copy' WHEN A.P_SERVICE_TYPE='COLLECTION' THEN 'DC Copy' WHEN A.P_SERVICE_TYPE='TRANSFER' THEN '' WHEN A.P_SERVICE_TYPE='RETURN' THEN '' ELSE '' END  CopyName ,
                FORMAT(A.DWB_DATE,'dd-MMM-yyyy') Date,FORMAT(A.CREATE_DATE,'HH:MM') Time,A.DWBNO ChallanNumber ,CMO.CityName FromCity,CMD.CityName ToCity,
                CNOR.CUSTOMER_NAME Consignor,CNEE.CUSTOMER_NAME Consignee,
                CNOR.GSTIN ConsignorGSTIN,CNEE.GSTIN ConsigneeGSTIN,A.OTHER_TRANSPORT OtherTransporterName, A.OTHER_LRNO OtherLRNumber,
                CNOR.ADDRESS ConsignorAddress,CNEE.ADDRESS ConsigneeAddress
                ,BMD.BRANCH_NAME +'<br />'+BMD.BRANCH_ADDRESS VinsumNameAndAddress
                FROM DWB_DATA A WITH(NOLOCK) 
                JOIN BRANCH_MASTER BMO ON (A.ORIGIN=BMO.BRANCH_CODE)
                JOIN CITYMASTER CMO ON (BMO.Branch_City=CMO.CityCode)
                JOIN BRANCH_MASTER BMD ON (A.DESTINATION=BMD.Branch_Code)
                JOIN CITYMASTER CMD ON (BMD.Branch_City=CMD.CityCode)
                JOIN CUSTOMER CNOR ON (A.SHIPPER_CODE=CNOR.CUSTOMER_CODE)
                JOIN CUSTOMER CNEE ON (A.CONSIGNEE_CODE=CNEE.CUSTOMER_CODE)
                WHERE A.P_SERVICE IN ('Packaging','Both') AND A.DWBNO='" + request.DocketNumber + @"'";

                var data = await _context.Database
                    .SqlQueryRaw<PackagingChallanResponse>(sql, request.DocketNumber)
                    .ToListAsync(cancellationToken);               

              

                PackagingChallanResponse response = data.FirstOrDefault();
                 

                response.ItemDetails = await GetItemDetails(request.DocketNumber, cancellationToken, request.RequestType);

                return response;
            }
            catch (Exception ex)
            {
                return new PackagingChallanResponse
                {
                   // Error = ex.Message.Replace("'", "").Replace("\"", "'").Replace("\r", "\\r").Replace("\n", "\\n")
                };
            }
        }

        public async Task<List<ItemDetails>> GetItemDetails(long DocketNo, CancellationToken cancellationToken,string requestType)
        {


            string query = @"SELECT DISTINCT A.PRODUCT_TYPE [RPEType], A.KIT_ID RPEIDSize,A.QUANTITY RPEQty,C.PART_NAME [Remarks],
            case when '" + requestType + "'='WITHVAL' then E.EWAY_BILL_VALUE else null end RATE,case when '" + requestType + "'='WITHVAL' then  E.HSN_CODE else null end HSN_CODE," +
            " case when '" + requestType + "'='WITHVAL' then A.QUANTITY*E.EWAY_BILL_VALUE else null end  AMT " +
            "  FROM DWBPRODUCTDETAIL A " +
            " JOIN DWB_DATA D ON (A.DWBNO=D.DWBNO)" +
            " JOIN RPE_ID_MASTER E ON (A.KIT_ID=E.RPE_ID) " +
            " LEFT JOIN RPE_KIT_MASTER B ON (A.MASTER_KIT_ID=B.KIT_SYSTEM_ID)" +
            " LEFT JOIN RPE_FLOW_MASTER C ON (B.KIT_SYSTEM_ID=C.RPE_KIT_ID AND C.FLOW_ID LIKE '%'+SUBSTRING(A.FLOW_ID,9,100)+'%')  WHERE D.DWBNO=  '" + DocketNo + @"'";

            var data = await _context.Database
                   .SqlQueryRaw<ItemDetails>(query, DocketNo)
                   .ToListAsync(cancellationToken);
            return data;
        }






    }
}
