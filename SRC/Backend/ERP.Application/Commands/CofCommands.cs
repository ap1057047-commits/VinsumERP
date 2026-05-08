using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Commands
{
    public class SaveCofCommand : IRequest<CofSaveResponse>
    {
        public string? CofNo { get; set; }
        public string? BookingBranch { get; set; }
        public string? CustomerCode { get; set; }
        public string? CustomerName { get; set; }
        public string? DispatchedFrom { get; set; }
        public string? DispatchedTo { get; set; }
        public string? TptMode { get; set; }
        public string? NoOfArticle { get; set; }
        public string? DeliveryStatus { get; set; }
        public string? ActualBookedWeight { get; set; }
        public string? DeliveredWeight { get; set; }
        public string? PkgMode { get; set; }
        public string? Remarks { get; set; }
        public string? TotalInvAmt { get; set; }
        public List<CofLine>? Lines { get; set; }
        public string? UserId { get; set; }
    }
}
