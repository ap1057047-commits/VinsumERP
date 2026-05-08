using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries;

public class GetUserMenusQuery : IRequest<List<MenuDto>>
{
    public Guid UserId { get; set; }
    public Guid BranchId { get; set; }
}
