using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Queries;

public class SearchMenuQuery : IRequest<ApiResponse<List<MenuSearchResponse>>>
{
    public string Prefix { get; set; } = string.Empty;
}