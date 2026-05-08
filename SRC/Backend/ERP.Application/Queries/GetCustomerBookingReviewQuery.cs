using MediatR;

namespace ERP.Application.Queries
{
    public class GetCustomerBookingReviewQuery : IRequest<List<Dictionary<string, object>>>
    {
        public string EffectiveDate { get; set; }

        public string FromDate { get; set; }

        public string ToDate { get; set; }
    }
}
