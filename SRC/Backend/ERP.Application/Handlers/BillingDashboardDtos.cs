using System;

namespace ERP.Application.Handlers;

public class BillingDashboardMetricDto
{
    public int Count { get; set; }

    public decimal Amount { get; set; }

    public string AsOfDate { get; set; } = string.Empty;
}

public class BillingDashboardSummaryDto
{
    public BillingDashboardMetricDto TotalUnbilled { get; set; } = new();

    public BillingDashboardMetricDto UndeliveredUnbilled { get; set; } = new();

    public BillingDashboardMetricDto DeliveredUnbilled { get; set; } = new();
}

public class CcpUnbilledShipmentMessageDto
{
    public string Message { get; set; } = string.Empty;
}

public class CcpUnbilledShipmentResponseDto
{
    public CcpUnbilledShipmentMessageDto? ResultSetA { get; set; }

    public CcpUnbilledShipmentMessageDto? ResultSetB { get; set; }

    public CcpUnbilledShipmentMessageDto? ResultSetC { get; set; }
}

