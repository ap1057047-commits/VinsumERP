using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Commands
{
    public class SaveAccountScheduleCommand : IRequest<SaveResultDto>
    {
        public List<AccountScheduleDto>? Items { get; set; }
        public string? User { get; set; }

        public SaveAccountScheduleCommand(List<AccountScheduleDto>? items, string? user)
        {
            Items = items;
            User = user;
        }
    }
}
