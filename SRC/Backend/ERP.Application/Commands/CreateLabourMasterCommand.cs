using ERP.Application.DTOs;
using MediatR; 

namespace ERP.Application.Commands
{
    // Assuming MediatR if used, but based on CreateSupplierCommand it seems to just be a class, 
    // and the handler takes it. Wait, CreateSupplierCommand didn't implement IRequest.
    // However, usually Handlers implement IRequestHandler<Command, Result>.
    // Let's check CreateSupplierCommandHandler again.
    // public async Task<ApiResponseDto<string>> Handle(CreateSupplierCommand command)
    // It's not implementing an interface explicitly in the snippet shown, or it's implicitly doing so.
    // But commonly MediatR commands implement IRequest<T>.
    // The snippet I saw: public class CreateSupplierCommandHandler { ... public async Task<ApiResponseDto<string>> Handle(CreateSupplierCommand command) }
    // This looks like a simple service class if it doesn't implement IRequestHandler.
    // But the folder is "Handlers".
    // I will just follow the exact pattern of CreateSupplierCommand.
    
    public class CreateLabourMasterCommand
    {
        public LabourMasterDto LabourMaster { get; set; }
        public string UserCode { get; set; } // For audit
    }
}
