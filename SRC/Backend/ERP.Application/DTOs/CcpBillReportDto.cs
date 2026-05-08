namespace ERP.Application.DTOs;

public class CcpBillReportRequest
{
    public string FromDate { get; set; }
    public string ToDate { get; set; }
    public string[] Branches { get; set; }
    public string[] BillingCustomers { get; set; }
    public bool Export { get; set; }
}

public class CcpBillReportResponse
{
    public List<Dictionary<string, object>> Data { get; set; }
    public byte[] CsvContent { get; set; }
    public string FileName { get; set; }
}
