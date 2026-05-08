using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Commands
{
    public class SaveTyreActionCommand : IRequest<TyreActionResponseDto>
    {
        public string VehicleNo { get; set; } = string.Empty;
        public string TyreNo { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public DateTime ActionDate { get; set; }
        public string Position { get; set; } = string.Empty;
        public decimal? CurrentKm { get; set; }
        public string Remarks { get; set; } = string.Empty;
        public string EntryBy { get; set; } = string.Empty;
    }
}

