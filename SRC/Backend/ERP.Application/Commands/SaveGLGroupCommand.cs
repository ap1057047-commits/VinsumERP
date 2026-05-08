using MediatR;

namespace ERP.Application.Commands
{
    public record SaveGLGroupCommand(
        string Nature,
        string Schedule,
        string GroupCode,
        string GroupDesc,
        string Status,
        string UserCode,
        bool IsUpdate
    ) : IRequest;
}
