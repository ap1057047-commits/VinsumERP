namespace ERP.Application.DTOs;

public class CcpBillUploadCustomer
{
    public string Id { get; set; }
    public string Text { get; set; }
}

public class CcpPendingInvoice
{
    public string InvNo { get; set; }
    public string InvDate { get; set; }
    public decimal BillAmount { get; set; }
}

public class CcpUploadRequest
{
    public string Branch { get; set; }
    public string UploadDate { get; set; }
    public string UserId { get; set; }
    public string Status { get; set; }
    public string Remarks { get; set; }
    public List<string> Invoices { get; set; }
}
