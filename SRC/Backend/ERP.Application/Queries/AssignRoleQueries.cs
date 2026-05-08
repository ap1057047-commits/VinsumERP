using MediatR;
using System.Collections.Generic;
using ERP.Application.DTOs;

namespace ERP.Application.Queries
{
    public class SearchUsersQuery : IRequest<List<UserOption>>
    {
        public string? Prefix { get; set; }
        public string? SearchTerm { get; set; }
    }

    public class GetUserEntriesQuery : IRequest<List<UserEntryItem>>
    {
        public string? UserCode { get; set; }
        public string? UserName { get; set; }
    }

    public class GetBranchesForRoleQuery : IRequest<List<BranchOption>>
    {
    }

    public class GetBranchEntriesForRoleQuery : IRequest<BranchEntryResponse>
    {
        public string? Branch { get; set; }
        public string? BranchId { get; set; }
    }
}
