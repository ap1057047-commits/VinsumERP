using MediatR;
using Microsoft.AspNetCore.Http;

namespace ERP.Application.Commands
{
    public class UploadHrPolicyCommand : IRequest<string>
    {
        public IFormFile File { get; set; }
    }
}
