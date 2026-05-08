using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Text;

namespace ERP.Application.Handlers;

public class GetCcpBranchesHandler : IRequestHandler<GetCcpBranchesQuery, List<BranchOption>>
{
    private readonly ERPContext _context;

    public GetCcpBranchesHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<List<BranchOption>> Handle(GetCcpBranchesQuery request, CancellationToken cancellationToken)
    {
        var connection = _context.Database.GetDbConnection();
        var wasOpen = connection.State == ConnectionState.Open;
        if (!wasOpen) await connection.OpenAsync(cancellationToken);

        try
        {
            var branches = new List<BranchOption>();
            var query = "SELECT BRANCH_CODE VALUE, BRANCH_CODE + ' > ' + BRANCH_NAME LABEL FROM BRANCH_MASTER WHERE ISACTIVE='Y' ORDER BY 1";

            using var command = connection.CreateCommand();
            command.CommandText = query;

            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                branches.Add(new BranchOption
                {
                    Value = reader["VALUE"].ToString(),
                    Label = reader["LABEL"].ToString()
                });
            }

            return branches;
        }
        finally
        {
            if (!wasOpen && connection.State == ConnectionState.Open)
                await connection.CloseAsync();
        }
    }
}

public class GetCcpBillingCustomersHandler : IRequestHandler<GetCcpBillingCustomersQuery, List<BranchOption>>
{
    private readonly ERPContext _context;

    public GetCcpBillingCustomersHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<List<BranchOption>> Handle(GetCcpBillingCustomersQuery request, CancellationToken cancellationToken)
    {
        var connection = _context.Database.GetDbConnection();
        var wasOpen = connection.State == ConnectionState.Open;
        if (!wasOpen) await connection.OpenAsync(cancellationToken);

        try
        {
            var customers = new List<BranchOption>();
            string query;

            if (string.IsNullOrEmpty(request.Branch))
            {
                query = @"SELECT CAST(CUSTOMER_CODE AS VARCHAR) + ' > ' + CUSTOMER_NAME LABEL, CUSTOMER_CODE VALUE 
                          FROM CUSTOMER 
                          WHERE ISNULL(ISACTIVE,'N')='Y' AND (CUSTOMER_NAME LIKE 'TATA%' OR CUSTOMER_NAME LIKE 'TML%') 
                          ORDER BY CUSTOMER_CODE";
            }
            else
            {
                query = @"SELECT CAST(CUSTOMER_CODE AS VARCHAR) + ' > ' + CUSTOMER_NAME LABEL, CUSTOMER_CODE VALUE 
                          FROM CUSTOMER 
                          WHERE BRANCH=@branch AND ISNULL(ISACTIVE,'N')='Y' AND (CUSTOMER_NAME LIKE 'TATA%' OR CUSTOMER_NAME LIKE 'TML%') 
                          ORDER BY CUSTOMER_CODE";
            }

            using var command = connection.CreateCommand();
            command.CommandText = query;

            if (!string.IsNullOrEmpty(request.Branch))
            {
                command.Parameters.Add(new SqlParameter("@branch", request.Branch));
            }

            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                customers.Add(new BranchOption
                {
                    Value = reader["VALUE"].ToString(),
                    Label = reader["LABEL"].ToString()
                });
            }

            return customers;
        }
        finally
        {
            if (!wasOpen && connection.State == ConnectionState.Open)
                await connection.CloseAsync();
        }
    }
}

public class GetCcpBillReportHandler : IRequestHandler<GetCcpBillReportQuery, CcpBillReportResponse>
{
    private readonly ERPContext _context;

    public GetCcpBillReportHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<CcpBillReportResponse> Handle(GetCcpBillReportQuery request, CancellationToken cancellationToken)
    {
        var connection = _context.Database.GetDbConnection();
        var wasOpen = connection.State == ConnectionState.Open;
        if (!wasOpen) await connection.OpenAsync(cancellationToken);

        try
        {
            var req = request.Request;
            var billingCustomer = req.BillingCustomers != null && req.BillingCustomers.Length > 0 ? req.BillingCustomers[0] : "";

            var sb = new StringBuilder();
            sb.Append(@"SELECT B.DWBNO as [LR Number],FORMAT(B.DWB_DATE,'dd-MMM-yy') as [LR Date], BH.GroupInvNumber as [BILL No],
                         FORMAT(BH.InvoiceDate,'dd-MMM-yy')  as [Bill Date],D.InvoiceNo as [TML Invoice No], FORMAT(d.Date,'dd-MMM-yy') as [TML Invoice Date],
                         C.CUSTOMER_NAME as [Consignor],C1.CUSTOMER_NAME as [Consignee],B.ORIGIN AS [From],B.DESTINATION AS [To],B.SERVICEMODE [MODE],D.ConsigneePartNo as [Part No],
                         D.ITEM_LENGTH AS LENGTH ,D.item_height AS HEIGHT ,D.ITEM_WIDTH  AS WIDTH,
                         D.ITEM_PKGS as [No. Of Box],D.ItemQty as [Qty],B.CHARGABLE_WEIGHT as [Charged weight],D.ITEM_RATE as [Rate],D.ITEM_CBM as [Per Part CBM],
                         D.ITEM_CBM_WEIGHT as TOTAL_CBM,(select aa.lorryid from mnfheader aa where  aa.mnfhdrid in (select max(bb.mnfhdrid) from tblmnfdetail bb
                         where  bb.dwbno=b.dwbno) and  aa.manifesttype in ('RC','LC')) as [Vehicle No] ,FORMAT(B.DWB_DATE, 'MMM') as [Month],BH.CustomerRef as [PO No],D.GRN_NUMBER as [GRN No],
                         D.ITEM_TOTAL as [AMOUNT],'Bill Prepared' as [Status],d.Remarks, B.DWB_DATE
                         FROM DWB_DATA B
                         JOIN Customer C ON C.CUSTOMER_CODE = B.SHIPPER_CODE
                         JOIN Customer C1 ON C1.CUSTOMER_CODE = B.CONSIGNEE_CODE
                         JOIN dwbitemdetails D ON D.DWBNO = B.DWBNO                        
                         LEFT JOIN  BillDetail BD ON BD.DWBNO = B.DWBNO
                         LEFT JOIN BillHeader BH ON BH.GroupInvNumber = BD.GroupInvNumber
                         WHERE B.ORIGIN = 'CCP' AND B.DESTINATION IN ('JSP', 'LKO', 'DWR', 'RDP', 'AMD', 'SND')
                         AND B.DWB_DATE BETWEEN @fromDate AND @toDate
                         AND B.BILL_CUSTOMER_CODE = @billingCustomer
                         AND BH.GroupInvNumber NOT IN (
                         SELECT GROUPINVNUMBER FROM BILLHEADER_EINVOICE WHERE CANCEL_STATUS = 'Y' )
                         UNION
                         SELECT B.DWBNO as [LR Number],FORMAT(B.DWB_DATE,'dd-MMM-yy') as [LR Date], '' as [BILL No],
                         '' as [Bill Date],D.InvoiceNo as [TML Invoice No], FORMAT(d.Date,'dd-MMM-yy') as [TML Invoice Date],
                         C.CUSTOMER_NAME as [Consignor],C1.CUSTOMER_NAME as [Consignee],B.ORIGIN AS [From],B.DESTINATION AS [To],B.SERVICEMODE [MODE],D.ConsigneePartNo as [Part No],
                         D.ITEM_LENGTH AS LENGTH ,D.item_height AS HEIGHT ,D.ITEM_WIDTH  AS WIDTH,
                         D.ITEM_PKGS as [No. Of Box],D.ItemQty as [Qty],B.CHARGABLE_WEIGHT as [Charged weight],RT.RATE as [Rate],RT.CBM_PER_PART as [Per Part CBM],
                         RT.CBM_PER_PART*D.ItemQty as [Total CBM],(select aa.lorryid from mnfheader aa where  aa.mnfhdrid in (select max(bb.mnfhdrid) from tblmnfdetail bb
                         where  bb.dwbno=b.dwbno) and  aa.manifesttype in ('RC','LC')) as [Vehicle No] ,FORMAT(B.DWB_DATE, 'MMM') as [Month],'' [PO No],D.GRN_NUMBER as [GRN No],
                         CAST((RT.FREIGHT_RATE_PER_100_2_DIGIT/100)*D.ItemQty AS DECIMAL(10,2)) as [AMOUNT],'Bill Pending-Rate Matched' as [Status],d.remarks, B.DWB_DATE
                         FROM DWB_DATA B
                         JOIN Customer C ON C.CUSTOMER_CODE = B.SHIPPER_CODE
                         JOIN Customer C1 ON C1.CUSTOMER_CODE = B.CONSIGNEE_CODE
                         JOIN dwbitemdetails D ON D.DWBNO = B.DWBNO
                         JOIN TATA_CCP_RATE RT ON B.DESTINATION=RT.PLNTCODE 
                         JOIN CT_PARTS_MASTER PM ON RT.SUPL_CODE=PM.SUPPLIER_CODE AND PM.PLNTCODE = RT.PLNTCODE AND PM.PART_NUMBER=RT.PARTNO
                         AND PM.CUSTOMER_CODE=B.SHIPPER_CODE
                         AND D.ConsigneePartNo=RT.PARTNO
                         WHERE B.ORIGIN = 'CCP' AND B.DESTINATION IN ('JSP', 'LKO', 'DWR', 'RDP', 'AMD', 'SND') AND B.BILL_CUSTOMER_CODE = @billingCustomer
                         AND B.DWB_DATE BETWEEN  @fromDate AND @toDate AND B.DWB_DATE BETWEEN RT.FROM_DATE  AND RT.TO_DATE
                         AND NOT EXISTS(SELECT 'X' FROM BillDetail BD WHERE  BD.DWBNO=B.DWBNO)
                         UNION
                         SELECT B.DWBNO as [LR Number],FORMAT(B.DWB_DATE,'dd-MMM-yy') as [LR Date], '' as [BILL No],
                         '' as [Bill Date],D.InvoiceNo as [TML Invoice No], FORMAT(d.Date,'dd-MMM-yy') as [TML Invoice Date],
                         C.CUSTOMER_NAME as [Consignor],C1.CUSTOMER_NAME as [Consignee],B.ORIGIN AS [From],B.DESTINATION AS [To],B.SERVICEMODE [MODE],D.ConsigneePartNo as [Part No],
                         D.ITEM_LENGTH AS LENGTH ,D.item_height AS HEIGHT ,D.ITEM_WIDTH  AS WIDTH,
                         D.ITEM_PKGS as [No. Of Box],D.ItemQty as [Qty],B.CHARGABLE_WEIGHT as [Charged weight],0 as [Rate],0 as [Per Part CBM],
                         D.ITEM_CBM_WEIGHT  as [Total CBM],(select aa.lorryid from mnfheader aa where  aa.mnfhdrid in (select max(bb.mnfhdrid) from tblmnfdetail bb
                         where  bb.dwbno=b.dwbno) and  aa.manifesttype in ('RC','LC')) as [Vehicle No] ,FORMAT(B.DWB_DATE, 'MMM') as [Month],'' [PO No],D.GRN_NUMBER as [GRN No],
                         0 as [Amount],'Bill Pending-Rate Not found ' as [Status],d.remarks, B.DWB_DATE
                         FROM DWB_DATA B
                         JOIN Customer C ON C.CUSTOMER_CODE = B.SHIPPER_CODE
                         JOIN Customer C1 ON C1.CUSTOMER_CODE = B.CONSIGNEE_CODE
                         JOIN dwbitemdetails D ON D.DWBNO = B.DWBNO
                         WHERE B.ORIGIN = 'CCP' AND B.DESTINATION IN ('JSP', 'LKO', 'DWR', 'RDP', 'AMD', 'SND') AND B.BILL_CUSTOMER_CODE = @billingCustomer
                         AND B.DWB_DATE BETWEEN @fromDate AND @toDate
                         AND NOT EXISTS(SELECT 'X' FROM BillDetail BD WHERE  BD.DWBNO=B.DWBNO)
                         AND NOT EXISTS (SELECT 'X' FROM TATA_CCP_RATE RT WHERE B.SHIPPER_CODE=RT.CUSTOMER_CODE AND B.DESTINATION=RT.PLNTCODE AND
                         D.ConsigneePartNo=RT.PARTNO AND B.DWB_DATE BETWEEN RT.FROM_DATE  AND RT.TO_DATE )
                         ORDER BY B.DWB_DATE DESC");

            using var command = connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Parameters.Add(new SqlParameter("@fromDate", req.FromDate));
            command.Parameters.Add(new SqlParameter("@toDate", req.ToDate));
            command.Parameters.Add(new SqlParameter("@billingCustomer", billingCustomer ?? string.Empty));

            var data = new List<Dictionary<string, object>>();
            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                var row = new Dictionary<string, object>();
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                }
                data.Add(row);
            }

            var response = new CcpBillReportResponse { Data = data };

            if (req.Export)
            {
                var csv = DataToCsv(data);
                response.CsvContent = Encoding.UTF8.GetBytes(csv);
                response.FileName = "CcpBillReport.csv";
            }

            return response;
        }
        finally
        {
            if (!wasOpen && connection.State == ConnectionState.Open)
                await connection.CloseAsync();
        }
    }

    private string DataToCsv(List<Dictionary<string, object>> data)
    {
        if (data == null || data.Count == 0) return string.Empty;

        var sb = new StringBuilder();
        var keys = data[0].Keys.ToList();

        foreach (var key in keys)
        {
            if (sb.Length > 0) sb.Append(",");
            sb.Append(key);
        }
        sb.AppendLine();

        foreach (var row in data)
        {
            for (int i = 0; i < keys.Count; i++)
            {
                if (i > 0) sb.Append(",");
                var val = row[keys[i]]?.ToString() ?? string.Empty;
                if (val.Contains(",") || val.Contains("\n") || val.Contains("\""))
                {
                    val = "\"" + val.Replace("\"", "\"\"") + "\"";
                }
                sb.Append(val);
            }
            sb.AppendLine();
        }

        return sb.ToString();
    }
}
