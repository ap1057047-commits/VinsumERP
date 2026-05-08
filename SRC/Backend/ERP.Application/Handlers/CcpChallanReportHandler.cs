using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Text;

namespace ERP.Application.Handlers;

public class GetCcpChallanReportHandler : IRequestHandler<GetCcpChallanReportQuery, CcpBillReportResponse>
{
    private readonly ERPContext _context;

    public GetCcpChallanReportHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<CcpBillReportResponse> Handle(GetCcpChallanReportQuery request, CancellationToken cancellationToken)
    {
        var connection = _context.Database.GetDbConnection();
        var wasOpen = connection.State == ConnectionState.Open;
        if (!wasOpen) await connection.OpenAsync(cancellationToken);

        try
        {
            var req = request.Request;
            var sb = new StringBuilder();

            sb.Append(@"SELECT A.DWBNO, FORMAT(A.DWB_DATE, 'dd-MM-yy') AS DKT_DT, A.ORIGIN, A.DESTINATION,
                C.MNFHDRID AS CLN_NO, C.MANIFESTTYPE AS CLN_TYPE, FORMAT(C.ManifestDate, 'dd-MM-yy') AS CLN_DT,
                C.LorryId AS VEHICLE_NO, D.CUSTOMER_NAME AS CONSIGNOR, E.CUSTOMER_NAME AS CONSIGNEE,
                A.PRODUCT_CODE AS MODE, ISNULL(CAST(A.CHARGABLE_WEIGHT AS DECIMAL(18,2)), 0.00) AS CH_WGT,
                ISNULL(CAST((SELECT SUM(CHARGEAMOUNT) FROM DWBCHARGESDETAILS WHERE DWBNO=A.DWBNO AND CHARGEID=5555) AS DECIMAL(18,2)), 0.00) AS COLLECTION,
                ISNULL(CAST((SELECT SUM(CHARGEAMOUNT) FROM DWBCHARGESDETAILS WHERE DWBNO=A.DWBNO AND CHARGEID=7777) AS DECIMAL(18,2)), 0.00) AS DLY_CHRG,
                BD.GROUPINVNUMBER AS BILL_NO, FORMAT(BD.INVOICEDATE, 'dd-MM-yy') AS BILL_DT
                FROM dwb_data A
                INNER JOIN Tblmnfdetail B ON A.DWBNO = B.Dwbno
                INNER JOIN MnfHeader C ON B.MNFHDRID = C.MNFHDRID
                INNER JOIN CUSTOMER D ON A.SHIPPER_CODE = D.CUSTOMER_CODE
                INNER JOIN CUSTOMER E ON A.CONSIGNEE_CODE = E.CUSTOMER_CODE
                LEFT JOIN BILLDETAIL BD ON BD.DWBNO = A.DWBNO AND BD.INVOICE_TYPE = 'R'
                WHERE 1=1");

            if (!string.IsNullOrEmpty(req.ChallanType))
            {
                sb.Append(" AND C.ManifestType = @challanType");
            }

            if (req.Origins != null && req.Origins.Length > 0)
            {
                sb.Append(" AND A.ORIGIN IN (");
                for (int i = 0; i < req.Origins.Length; i++)
                {
                    sb.Append(i == 0 ? "@o" + i : ",@o" + i);
                }
                sb.Append(")");
            }

            if (req.Destinations != null && req.Destinations.Length > 0)
            {
                sb.Append(" AND A.DESTINATION IN (");
                for (int i = 0; i < req.Destinations.Length; i++)
                {
                    sb.Append(i == 0 ? "@d" + i : ",@d" + i);
                }
                sb.Append(")");
            }

            if (!string.IsNullOrEmpty(req.FromDate))
            {
                sb.Append(" AND A.DWB_DATE >= @fromDate");
            }

            if (!string.IsNullOrEmpty(req.ToDate))
            {
                sb.Append(" AND A.DWB_DATE <= @toDate");
            }

            sb.Append(" ORDER BY A.DWB_DATE DESC");

            using var command = connection.CreateCommand();
            command.CommandText = sb.ToString();

            if (!string.IsNullOrEmpty(req.ChallanType))
            {
                command.Parameters.Add(new SqlParameter("@challanType", req.ChallanType));
            }

            if (req.Origins != null)
            {
                for (int i = 0; i < req.Origins.Length; i++)
                {
                    command.Parameters.Add(new SqlParameter("@o" + i, req.Origins[i]));
                }
            }

            if (req.Destinations != null)
            {
                for (int i = 0; i < req.Destinations.Length; i++)
                {
                    command.Parameters.Add(new SqlParameter("@d" + i, req.Destinations[i]));
                }
            }

            if (!string.IsNullOrEmpty(req.FromDate))
            {
                command.Parameters.Add(new SqlParameter("@fromDate", req.FromDate));
            }

            if (!string.IsNullOrEmpty(req.ToDate))
            {
                command.Parameters.Add(new SqlParameter("@toDate", req.ToDate));
            }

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
                response.FileName = "CcpChallanReport.csv";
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
