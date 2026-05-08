using ERP.Application.Handlers;
using MediatR;

namespace ERP.Application.Queries;

public record GetBillingDashboardSummaryQuery() : IRequest<BillingDashboardSummaryDto>;

public record GetCcpUnbilledShipmentsQuery(string EmpCode) : IRequest<CcpUnbilledShipmentResponseDto>;










