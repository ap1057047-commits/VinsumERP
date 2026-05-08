using System;
using System.Collections.Generic;
using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries;

public record GetBillDispatchBranchesQuery() : IRequest<IReadOnlyList<BillDispatchBranchDto>>;

public record GetBillDispatchDetailsQuery(DateTime DispatchDate, string BranchCode) : IRequest<BillDispatchDetailsDto?>;

public record GetBillDispatchByNumberQuery(string BillDispatchNo) : IRequest<BillDispatchDetailsDto?>;










