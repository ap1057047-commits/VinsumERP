using ERP.Application.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Commands
{
    public record SubmitVisitFeedbackCommand(
        List<FeedbackRowDto> Rows,
        string UserCode,
        string VisitedBy
    ) : IRequest<string>;
}
