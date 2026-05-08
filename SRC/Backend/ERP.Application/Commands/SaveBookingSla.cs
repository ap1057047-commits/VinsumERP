using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Commands
{
    public class SaveBookingSla : IRequest
    {
        public BookingSlaSaveRequest Data { get; set; }
    }
}
