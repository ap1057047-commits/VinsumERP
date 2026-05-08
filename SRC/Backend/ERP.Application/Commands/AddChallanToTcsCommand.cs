using ERP.Application.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Commands
{
    public class AddChallanToTcsCommand : IRequest<AddChallanToTcsResult>
    {
        public string ChallanNo { get; set; } = string.Empty;
        public string TcsNo { get; set; } = string.Empty;
    }
}
