using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Commands;

public class UploadCcpBillCommand : IRequest<object>
{
    public CcpUploadRequest Request { get; set; }
}

public class UpdateCcpDocketCommand : IRequest<object>
{
    public CcpDocketUpdatePayload Payload { get; set; }
}

public class SubmitCcpShipmentCommand : IRequest<object>
{
    public CcpShipmentRequest Request { get; set; }
}
