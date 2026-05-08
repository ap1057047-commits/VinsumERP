using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Queries;

public class GetCcpBranchesQuery : IRequest<List<BranchOption>>
{
}

public class GetCcpBillingCustomersQuery : IRequest<List<BranchOption>>
{
    public string Branch { get; set; }
}

public class GetCcpBillReportQuery : IRequest<CcpBillReportResponse>
{
    public CcpBillReportRequest Request { get; set; }
}

public class GetCcpUploadCustomersQuery : IRequest<List<CcpBillUploadCustomer>>
{
}

public class GetCcpPendingInvoicesQuery : IRequest<List<CcpPendingInvoice>>
{
    public string Branch { get; set; }
    public string CustomerFull { get; set; }
}

public class GetCcpZonesQuery : IRequest<List<object>>
{
    public string BranchType { get; set; }
    public string BranchCode { get; set; }
}

public class GetCcpChallanSummaryQuery : IRequest<List<Dictionary<string, object>>>
{
    public string Zone { get; set; }
}

public class GetCcpManifestQuery : IRequest<List<Dictionary<string, object>>>
{
    public string Branch { get; set; }
    public string ManifestType { get; set; }
}

public class GetCcpChallanReportQuery : IRequest<CcpBillReportResponse>
{
    public CcpChallanReportRequest Request { get; set; }
}

public class GetCcpDashboardMenuQuery : IRequest<List<object>>
{
}

public class GetCcpDashboardBranchesQuery : IRequest<List<object>>
{
}

public class GetCcpMonthlyReportQuery : IRequest<List<object>>
{
    public string Month { get; set; }
    public string Year { get; set; }
    public string Branch { get; set; }
}

public class GetCcpDayReportQuery : IRequest<List<object>>
{
    public string Branch { get; set; }
}

public class GetCcpDwbQuery : IRequest<Dictionary<string, object>>
{
    public string DwbNo { get; set; }
}

public class GetCcpShipmentPendingQuery : IRequest<List<object>>
{
}
