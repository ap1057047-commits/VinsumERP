using ERP.Application.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Data;

namespace ERP.Application.Queries.SalaryProcAttendance
{
    public class ExportSalaryProcAttendanceQuery : IRequest<ApiResponseDto<DataTable>>
    {
        public string LoggedInUserCode { get; set; }
        public string TargetEmployeeId { get; set; } // "ALL" or specific ID
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
    }
}
