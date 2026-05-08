using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Queries
{
    public class GetBranchesForBookingQuery : IRequest<List<BranchInfo>>
    {
        public BookingUserType UserType { get; set; } = BookingUserType.CRPRT;
        public string UserBranch { get; set; } = string.Empty;
    }
}