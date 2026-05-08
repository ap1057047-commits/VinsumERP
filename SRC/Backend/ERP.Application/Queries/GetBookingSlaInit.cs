using MediatR;
using ERP.Application.DTOs;

public class GetBookingSlaInit : IRequest<BookingSlaInitDto>
{
    public string Branch { get; set; }
}
