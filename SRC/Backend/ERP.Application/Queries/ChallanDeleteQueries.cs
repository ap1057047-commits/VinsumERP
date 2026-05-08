using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries;

public record GetChallanForDeleteQuery(string ChallanNo) : IRequest<ChallanDeleteDto?>;

public record DeleteChallanCommand(string ChallanNo, string DeletedBy) : IRequest<DeleteChallanResultDto>;









