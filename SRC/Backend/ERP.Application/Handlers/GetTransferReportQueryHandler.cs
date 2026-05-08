using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Handlers
{
    public class GetTransferReportQueryHandler : IRequestHandler<GetTransferReportQuery, List<TransferReportDto>>
    {
        private readonly ERPContext _dbContext;

        public GetTransferReportQueryHandler(ERPContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<TransferReportDto>> Handle(GetTransferReportQuery request, CancellationToken cancellationToken)
        {
            string strQuery = @"
            SELECT 
                DISTINCT(A.Request_No) AS RequestNo,
                A.Lr_No AS LrNo,
                A.From_customer AS FromCustomer,
                CNOR.CUSTOMER_NAME AS FromCustName,
                A.To_Customer AS ToCustomer,
                CNEE.CUSTOMER_NAME AS ToCustName,
                A.Invoice_No AS InvoiceNo,
                B.PART_NAME AS PartName,
                B.FLOW_ID AS FlowId,
                B.QTY AS Qty,
                KM.KIT_TYPE AS KitType,
                format(A.On_date,'dd-MMM-yyy') AS OnDate,
                FORMAT(A.TRANSFER_OUT_DATE,'dd-MMM-yyy') AS TransferOutDate,
                A.Transporter_Name AS TransporterName,
                A.Ref_Po_No AS RefPoNo
            FROM 
                Transferout_Header A 
                JOIN Transferout_Detail B ON (A.REQUEST_NO=B.REQUEST_NO)
                JOIN CUSTOMER CNOR ON (A.FROM_CUSTOMER=CNOR.CUSTOMER_CODE)
                JOIN CUSTOMER CNEE ON (A.TO_CUSTOMER=CNEE.CUSTOMER_CODE)
                JOIN RPE_FLOW_MASTER FM ON (LEFT(RIGHT(B.Flow_Id,6),4)=FM.FLOW_SYSTEM_ID AND FM.FLOW_SYSTEM_PART_ID=RIGHT(B.Flow_Id,2))
                JOIN RPE_KIT_MASTER KM ON (FM.RPE_KIT_ID=KM.KIT_SYSTEM_ID)
            WHERE 
                A.TRANSFER_OUT_DATE BETWEEN @FromDate AND @ToDate";

            var parameters = new[]
            {
                new SqlParameter("@FromDate", request.FromDate),
                new SqlParameter("@ToDate", request.ToDate)
            };

            return await _dbContext.Database
                .SqlQueryRaw<TransferReportDto>(strQuery, parameters)
                .ToListAsync(cancellationToken);
        }
    }
}
