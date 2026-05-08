using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries;

public record GetChallanForUpdateQuery(string ChallanNo) : IRequest<ChallanUpdateDto?>;

public record GetChallanUpdateBranchesQuery(string? TcsNo, string? FromBranch) : IRequest<List<ChallanBranchDto>>;

public record SearchChallanUpdateVehiclesQuery(string SearchTerm) : IRequest<List<ChallanVehicleDto>>;

public record UpdateChallanCommand(
    string ChallanNo,
    string? ChallanDate,
    string? FromBranch,
    string ToBranch,
    string? ChallanType,
    string Mode,
    string VehicleNo,
    string? TcsNo,
    long? Packages,
    decimal? Weight,
    string Status,
    string? ModifiedBy = null) : IRequest<UpdateChallanResultDto>;









