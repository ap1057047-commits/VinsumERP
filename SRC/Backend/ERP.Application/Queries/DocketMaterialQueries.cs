using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries;

public record GetDocketMaterialsQuery() : IRequest<IReadOnlyList<DocketMaterialDto>>;

public record GetDocketMaterialByBillQuery(string BillNo) : IRequest<DocketMaterialDetailsDto?>;

public record UpdateDocketMaterialCommand(string BillNo, string MaterialCode, string UpdatedBy) : IRequest<UpdateDocketMaterialResultDto>;










