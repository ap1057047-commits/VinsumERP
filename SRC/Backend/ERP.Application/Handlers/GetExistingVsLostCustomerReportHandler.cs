using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class GetExistingVsLostCustomerReportHandler : IRequestHandler<GetExistingVsLostCustomerReportQuery, List<ExistingVsLostCustomerDto>>
    {
        private readonly ERPContext _dbContext;

        public GetExistingVsLostCustomerReportHandler(ERPContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<ExistingVsLostCustomerDto>> Handle(
        GetExistingVsLostCustomerReportQuery request,
        CancellationToken cancellationToken)
        {
            string sql = request.ReportType == "Booking"
                ? GetBookingQuery()
                : GetDeliveryQuery();

            var parameters = new List<SqlParameter>()
            {
                new SqlParameter("@FromDate", request.FromDate),
                new SqlParameter("@ToDate", request.ToDate)
            };

            return await _dbContext.Database
                .SqlQueryRaw<ExistingVsLostCustomerDto>(sql, parameters.ToArray())
                .ToListAsync(cancellationToken);
        }

        private string GetBookingQuery()
        {
            return @"
        SELECT 
            BM.NEW_ZONE AS Zone,
            BM.BRANCH_CODE AS Branch,
            CNOR.CUSTOMER_CODE AS CustomerCode,
            CNOR.CUSTOMER_NAME AS CustomerName,
            DWB.PAYMENT_TYPE AS PaymentType,
            FORMAT(DWB.DWB_DATE,'MMMyyyy') AS Month,
            COUNT(DISTINCT DWB.DWBNO) AS Dockets,
            SUM(DWB.ACTUALWEIGHT) AS Weight,
            SUM(DWB.TOTAL_CHARGE) AS Amount
        FROM CUSTOMER CNOR
        JOIN DWB_DATA DWB ON DWB.SHIPPER_CODE = CNOR.CUSTOMER_CODE 
            AND CAST(DWB.DWB_DATE AS DATE) BETWEEN @FromDate AND @ToDate
            AND DWB.PAYMENT_TYPE IN ('TBB','BOD')
        JOIN BRANCH_MASTER BM ON CNOR.BRANCH = BM.BRANCH_CODE
        WHERE CNOR.PAN_NUMBER <> 'AASCA2569B'
        GROUP BY BM.NEW_ZONE,BM.BRANCH_CODE,CNOR.CUSTOMER_CODE,
                 CNOR.CUSTOMER_NAME,DWB.PAYMENT_TYPE,FORMAT(DWB.DWB_DATE,'MMMyyyy')

        UNION

        SELECT DISTINCT
            BM.NEW_ZONE AS Zone,
            BM.BRANCH_CODE AS Branch,
            CNOR.CUSTOMER_CODE AS CustomerCode,
            CNOR.CUSTOMER_NAME AS CustomerName,
            DWB.PAYMENT_TYPE AS PaymentType,
            CAST(NULL AS NVARCHAR(20)) AS Month,
            CAST(NULL AS INT) AS Dockets,
            CAST(NULL AS DECIMAL(18,2)) AS Weight,
            CAST(NULL AS DECIMAL(18,2)) AS Amount
        FROM CUSTOMER CNOR
        JOIN DWB_DATA DWB ON DWB.SHIPPER_CODE = CNOR.CUSTOMER_CODE 
            AND CAST(DWB.DWB_DATE AS DATE) BETWEEN 
                DATEADD(MM,-12,DATEADD(DD,-1,@FromDate)) 
                AND DATEADD(DD,-1,@FromDate)
            AND DWB.PAYMENT_TYPE IN ('TBB','BOD')
        JOIN BRANCH_MASTER BM ON CNOR.BRANCH = BM.BRANCH_CODE
        WHERE CNOR.PAN_NUMBER <> 'AASCA2569B'
        AND CNOR.CUSTOMER_CODE NOT IN (
            SELECT DISTINCT SHIPPER_CODE 
            FROM DWB_DATA 
            WHERE CAST(DWB_DATE AS DATE) BETWEEN @FromDate AND @ToDate 
                AND PAYMENT_TYPE IN ('TBB','BOD')
        )
        ORDER BY Zone, Branch, CustomerName, PaymentType;
        ";
        }

        private string GetDeliveryQuery()
        {
            return @"
        SELECT 
            BM.NEW_ZONE AS Zone,
            BM.BRANCH_CODE AS Branch,
            CNOR.CUSTOMER_CODE AS CustomerCode,
            CNOR.CUSTOMER_NAME AS CustomerName,
            DWB.PAYMENT_TYPE AS PaymentType,
            FORMAT(DWB.DELIVERY_TIME,'MMMyyyy') AS Month,
            COUNT(DISTINCT DWB.DWBNO) AS Dockets,
            SUM(DWB.ACTUALWEIGHT) AS Weight,
            SUM(DWB.TOTAL_CHARGE) AS Amount
        FROM CUSTOMER CNOR
        JOIN DWB_DATA DWB ON DWB.CONSIGNEE_CODE = CNOR.CUSTOMER_CODE 
            AND CAST(DWB.DELIVERY_TIME AS DATE) BETWEEN @FromDate AND @ToDate
            AND DWB.PAYMENT_TYPE IN ('TBB','BOD')
        JOIN BRANCH_MASTER BM ON CNOR.BRANCH = BM.BRANCH_CODE
        WHERE CNOR.PAN_NUMBER <> 'AASCA2569B'
        GROUP BY BM.NEW_ZONE,BM.BRANCH_CODE,CNOR.CUSTOMER_CODE,
                 CNOR.CUSTOMER_NAME,DWB.PAYMENT_TYPE,
                 FORMAT(DWB.DELIVERY_TIME,'MMMyyyy')

        UNION

        SELECT DISTINCT
            BM.NEW_ZONE AS Zone,
            BM.BRANCH_CODE AS Branch,
            CNOR.CUSTOMER_CODE AS CustomerCode,
            CNOR.CUSTOMER_NAME AS CustomerName,
            DWB.PAYMENT_TYPE AS PaymentType,
            CAST(NULL AS NVARCHAR(20)) AS Month,
            CAST(NULL AS INT) AS Dockets,
            CAST(NULL AS DECIMAL(18,2)) AS Weight,
            CAST(NULL AS DECIMAL(18,2)) AS Amount
        FROM CUSTOMER CNOR
        JOIN DWB_DATA DWB ON DWB.CONSIGNEE_CODE = CNOR.CUSTOMER_CODE 
            AND CAST(DWB.DELIVERY_TIME AS DATE) BETWEEN 
                DATEADD(MM,-12,DATEADD(DD,-1,@FromDate)) 
                AND DATEADD(DD,-1,@FromDate)
            AND DWB.PAYMENT_TYPE IN ('TBB','BOD')
        JOIN BRANCH_MASTER BM ON CNOR.BRANCH = BM.BRANCH_CODE
        WHERE CNOR.PAN_NUMBER <> 'AASCA2569B'
        AND CNOR.CUSTOMER_CODE NOT IN (
            SELECT DISTINCT CONSIGNEE_CODE 
            FROM DWB_DATA 
            WHERE CAST(DELIVERY_TIME AS DATE) BETWEEN @FromDate AND @ToDate 
                AND PAYMENT_TYPE IN ('TBB','BOD')
        )
        ORDER BY Zone, Branch, CustomerName, PaymentType;
        ";
        }
    }
}
