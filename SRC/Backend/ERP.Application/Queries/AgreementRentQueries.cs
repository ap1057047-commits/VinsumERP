using MediatR;
using System.Collections.Generic;
using ERP.Application.DTOs;

namespace ERP.Application.Queries
{
    public class GetRentIdsQuery : IRequest<List<RentIdOption>>
    {
        public string Branch { get; set; }
    }

    public class GetAgreementBranchesQuery : IRequest<List<string>>
    {
    }

    public class GetFinancialYearsQuery : IRequest<List<FinancialYearOption>>
    {
    }

    public class SearchOwnerQuery : IRequest<List<string>>
    {
        public string SearchTerm { get; set; }
        public string Branch { get; set; }
    }

    public class GetAgreementBranchAddressQuery : IRequest<List<Dictionary<string, object>>>
    {
        public string Branch { get; set; }
    }

    public class GetRentDetailQuery : IRequest<List<Dictionary<string, object>>>
    {
        public string RentId { get; set; }
    }
}
