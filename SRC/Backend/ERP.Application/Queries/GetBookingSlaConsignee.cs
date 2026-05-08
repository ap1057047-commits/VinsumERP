using ERP.Application.DTOs;

using MediatR;
using System.Collections.Generic;

public class GetBookingSlaConsignee : IRequest<List<DropdownItemDto>>
{
    public string DeliveryBranch { get; set; }
}
