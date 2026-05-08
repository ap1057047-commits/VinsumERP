using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Commands
{
    public class SaveRoleCommand : IRequest<string>
    {
        public string? Mode { get; set; }
        public string? UserCode { get; set; }
        public string? Branch { get; set; }
        public string? Limit { get; set; }
        public string? Identifier { get; set; }
        public System.Collections.Generic.List<SaveItem>? Items { get; set; }
    }

    public class SaveItem
    {
        public string? MenuId { get; set; }
        public bool IsChecked { get; set; }
        public string? Value { get; set; }
    }
}
