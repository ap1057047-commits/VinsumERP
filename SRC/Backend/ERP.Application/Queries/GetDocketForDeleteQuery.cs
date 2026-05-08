using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries;

public record GetDocketForDeleteQuery(string DocketNo) : IRequest<DocketDeleteSummaryDto?>;




