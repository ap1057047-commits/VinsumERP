using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class BillingSearchCustomersHandler : IRequestHandler<BillingSearchCustomersQuery, List<string>>
    {
        private readonly ERPContext _context;

        public BillingSearchCustomersHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<string>> Handle(BillingSearchCustomersQuery request, CancellationToken cancellationToken)
        {
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen)
            {
                await connection.OpenAsync(cancellationToken);
            }

            try
            {
                var term = request.SearchTerm ?? string.Empty;
                var sql = "select customer_name + '>' + convert(varchar,CUSTOMER_CODE) as vendor from Customer where IsActive='Y' and customer_name like @term";

                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.Parameters.Add(new SqlParameter("@term", "%" + term + "%"));

                    var dt = new DataTable();
                    using (var adapter = new SqlDataAdapter((SqlCommand)cmd))
                    {
                        adapter.Fill(dt);
                    }

                    var list = new List<string>();
                    foreach (DataRow r in dt.Rows) list.Add(r["vendor"].ToString());
                    return list;
                }
            }
            finally
            {
                if (!wasOpen && connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }
    }

    public class SearchBranchHandler : IRequestHandler<SearchBranchQuery, List<string>>
    {
        private readonly ERPContext _context;

        public SearchBranchHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<string>> Handle(SearchBranchQuery request, CancellationToken cancellationToken)
        {
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen)
            {
                await connection.OpenAsync(cancellationToken);
            }

            try
            {
                var term = request.SearchTerm ?? string.Empty;
                var sql = "select branch_name + '>' + branch_code as vendor from branch_master where IsActive='Y' and (Branch_Code like @term or branch_name like @term)";

                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.Parameters.Add(new SqlParameter("@term", "%" + term + "%"));

                    var dt = new DataTable();
                    using (var adapter = new SqlDataAdapter((SqlCommand)cmd))
                    {
                        adapter.Fill(dt);
                    }

                    var list = new List<string>();
                    foreach (DataRow r in dt.Rows) list.Add(r["vendor"].ToString());
                    return list;
                }
            }
            finally
            {
                if (!wasOpen && connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }
    }

    public class GetBillingReportHandler : IRequestHandler<GetBillingReportQuery, List<Dictionary<string, object>>>
    {
        private readonly ERPContext _context;

        public GetBillingReportHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<Dictionary<string, object>>> Handle(GetBillingReportQuery request, CancellationToken cancellationToken)
        {
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen)
            {
                await connection.OpenAsync(cancellationToken);
            }

            try
            {
                // base SQL from legacy form
                var sql = @"select branch, bh.groupinvnumber, case when createdby like '%OLD%' then branchinvnumber else null end branchinvnumber, convert(varchar,bh.InvoiceDate,106) as InvoiceDate, 
            bh.customercode, CUSTOMERNAME, case when isnull(convert(varchar,BillAmount),'')='' then 0 else BillAmount end BillAmount, 
            case when isnull(convert(varchar,tax1),'')='' then 0 else tax1 end tax1, case when isnull(convert(varchar,tax2),'')='' then 0 else tax2 end tax2, 
            case when isnull(convert(varchar,tax3),'')='' then 0 else tax3 end tax3, case when isnull(convert(varchar,totalamount),'')='' then 0 else totalamount end totalamount, 
            convert(varchar,Submission_Date,106) as Submission_Date, case when bh.groupinvnumber in (select GroupInvNumber from PaymentAdjustment)
            then 'Receipt' else 'Pending' end as 'Status' from  BillHeader bh  
            where bh.CUSTOMERCODE IN (SELECT CustomerCode  FROM CUSTOMER_ALIPL ca) AND (bh.groupinvnumber >1799000000 OR bh.groupinvnumber LIKE '1718%') AND InvoiceDate BETWEEN @fromDate AND @toDate";

                var where = string.Empty;
                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@fromDate", request.FromDate),
                    new SqlParameter("@toDate", request.ToDate)
                };

                if (!string.IsNullOrEmpty(request.Type) && request.Type.Equals("Customer", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(request.SearchText))
                {
                    // expected format: name>code
                    var parts = request.SearchText.Split('>');
                    var code = parts.Length > 1 ? parts[1] : request.SearchText;
                    where = " and customercode = @custCode";
                    parameters.Add(new SqlParameter("@custCode", code));
                }
                else if (!string.IsNullOrEmpty(request.Type) && request.Type.Equals("Branch", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(request.SearchText))
                {
                    var parts = request.SearchText.Split('>');
                    var code = parts.Length > 1 ? parts[1] : request.SearchText;
                    where = " and branch = @branchCode";
                    parameters.Add(new SqlParameter("@branchCode", code));
                }

                var finalSql = sql + where + " order by InvoiceDate";

                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = finalSql;
                    foreach (var p in parameters)
                    {
                        cmd.Parameters.Add(p);
                    }

                    var dt = new DataTable();
                    using (var adapter = new SqlDataAdapter((SqlCommand)cmd))
                    {
                        adapter.Fill(dt);
                    }

                    var list = new List<Dictionary<string, object>>();
                    foreach (DataRow r in dt.Rows)
                    {
                        var obj = new Dictionary<string, object>();
                        foreach (DataColumn c in dt.Columns) obj[c.ColumnName] = r[c.ColumnName];
                        list.Add(obj);
                    }
                    return list;
                }
            }
            finally
            {
                if (!wasOpen && connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }
    }

    public class GetCooperBillDetailHandler : IRequestHandler<GetCooperBillDetailQuery, List<Dictionary<string, object>>>
    {
        private readonly ERPContext _context;

        public GetCooperBillDetailHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<Dictionary<string, object>>> Handle(GetCooperBillDetailQuery request, CancellationToken cancellationToken)
        {
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen)
            {
                await connection.OpenAsync(cancellationToken);
            }

            try
            {
                var paramList = new List<SqlParameter>();
                var placeholders = new List<string>();
                for (int i = 0; i < request.InvoiceNumbers.Length; i++)
                {
                    var name = "@p" + i;
                    placeholders.Add(name);
                    paramList.Add(new SqlParameter(name, request.InvoiceNumbers[i]));
                }

                var inClause = string.Join(",", placeholders);

                var sql = @"SELECT DI.INVOICENO,BH.GROUPINVNUMBER,CONVERT(VARCHAR,BH.INVOICEDATE,106) INVOICE_DATE,DWB.DWBNO,CONVERT(VARCHAR,DWB.DWB_DATE,106) DWB_DATE,CNOR.CUSTOMER_NAME [CNOR],CNEE.CUSTOMER_NAME [CNEE],
        ORG.BRANCH_NAME ORIGIN,DEST.BRANCH_NAME DESTINATION,DWB.TOTAL_PCS,ISNULL(DWB.RATE,(CAST(ROUND(FD.FREIGHT/DWB.CHARGABLE_WEIGHT,2) AS DECIMAL(18,2)))) AS 'RATE',ISNULL(FD.FREIGHT,0) FREIGHT,
        ISNULL(FD.COLLECTION,0) AS 'COLLCH', ISNULL(FD.DELIVERY,0) AS 'DELCH',
        ISNULL(FD.FOV,0) ROV, ISNULL(FD.FOD,0) 'FODCOD', ISNULL(FD.[WH CHG],0) AS 'WHCH', ISNULL(FD.HAMALI,0) HAMALI, ISNULL(FD.[ESS CHG],0) AS 'FUELCH',   
        ISNULL(FD.[AWB CHG],0) AS 'AWBCH', ISNULL(FD.MISC,0) AS 'MISCCH', 
        ISNULL(FD.FREIGHT,0) + ISNULL(FD.DWB,0) + ISNULL(FD.FOV,0) + ISNULL(FD.FOD,0) + ISNULL(FD.COLLECTION,0) + ISNULL(FD.HAMALI,0) + ISNULL(FD.DELIVERY,0) +
        ISNULL(FD.MISC,0) + ISNULL(FD.[ESS CHG],0) + ISNULL(FD.[WH CHG],0) + ISNULL(FD.[AWB CHG],0) AS'TOTAL'
        FROM BILLHEADER BH WITH(NOLOCK) 
        JOIN BILLDETAIL BD WITH(NOLOCK) ON (BH.GROUPINVNUMBER=BD.GROUPINVNUMBER)
        JOIN DWB_DATA DWB WITH(NOLOCK) ON (BD.DWBNO=DWB.DWBNO)
        JOIN CUSTOMER CNOR WITH(NOLOCK) ON (DWB.SHIPPER_CODE=CNOR.CUSTOMER_CODE)
        JOIN CUSTOMER CNEE WITH(NOLOCK) ON (DWB.CONSIGNEE_CODE=CNEE.CUSTOMER_CODE)
        JOIN BRANCH_MASTER ORG WITH(NOLOCK) ON (DWB.ORIGIN=ORG.BRANCH_CODE)
        JOIN BRANCH_MASTER DEST WITH(NOLOCK) ON (DWB.DESTINATION=DEST.BRANCH_CODE)
        LEFT JOIN DWBITEMDETAILS DI WITH(NOLOCK) ON (DWB.DWBNO=DI.DWBNO)
        LEFT JOIN (SELECT DWBNO, FREIGHT, DWB, FOV, FOD, COLLECTION, HAMALI, DELIVERY, MISC, [ESS CHG], [WH CHG], [AWB CHG]
        FROM (SELECT DWBNO, CHARGETYPE, CHARGEAMOUNT FROM DWBCHARGESDETAILS) AS SOURCETABLE PIVOT ( SUM(CHARGEAMOUNT) 
        FOR CHARGETYPE IN(FREIGHT, DWB, FOV, FOD, COLLECTION,HAMALI,DELIVERY,MISC,[ESS CHG],[WH CHG], [AWB CHG])
        ) AS PIVOTTABLE) FD ON (DWB.DWBNO=FD.DWBNO)
        WHERE BH.GROUPINVNUMBER in (" + inClause + ") ORDER BY BH.GROUPINVNUMBER";

                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = sql;
                    foreach (var p in paramList)
                    {
                        cmd.Parameters.Add(p);
                    }

                    var dt = new DataTable();
                    using (var adapter = new SqlDataAdapter((SqlCommand)cmd))
                    {
                        adapter.Fill(dt);
                    }

                    var list = new List<Dictionary<string, object>>();
                    foreach (DataRow r in dt.Rows)
                    {
                        var obj = new Dictionary<string, object>();
                        foreach (DataColumn c in dt.Columns) obj[c.ColumnName] = r[c.ColumnName];
                        list.Add(obj);
                    }
                    return list;
                }
            }
            finally
            {
                if (!wasOpen && connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }
    }
}
