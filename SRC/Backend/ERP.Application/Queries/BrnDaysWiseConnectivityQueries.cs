using MediatR;
using System.Collections.Generic;

namespace ERP.Application.Queries;

public class GetBrnDaysWiseConnectivityDataQuery : IRequest<List<Dictionary<string, object>>>
{
}
