using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class SearchChallanQueryHandler
        : IRequestHandler<SearchChallanQuery, SearchChallanResponseDto>
    {
        private readonly ERPContext _context;

        public SearchChallanQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<SearchChallanResponseDto> Handle(
            SearchChallanQuery request,
            CancellationToken cancellationToken)
        {
            var response = new SearchChallanResponseDto
            {
                Lines = new List<ChallanLineDto>(),
                Employees = new List<EmployeeDropdownDto>()
            };

            using var connection = _context.Database.GetDbConnection();
            await connection.OpenAsync(cancellationToken);

            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = @"
select MnfHdrId, convert(varchar, ManifestDate,106), FromBrn, ToBrn, Mode,
isnull(LorryId,Flight_Train_No), manifestpcs, manifestweight
from mnfheader
where ManifestType in ('RC','LC','SC')
and Ack_Ind='N'
and tobrn='" + request.BranchCode + @"'
and MnfHdrId='" + request.ChallanNo + @"'";

                using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
                if (!reader.Read())
                {
                    response.ValidationMessage = "No Details Found";
                    return response;
                }

                response.Header = new ChallanHeaderDto
                {
                    ChallanNo = reader[0]?.ToString(),
                    ChallanDate = reader[1]?.ToString(),
                    FromBranch = reader[2]?.ToString(),
                    ToBranch = reader[3]?.ToString(),
                    Mode = reader[4]?.ToString(),
                    VehicleNo = reader[5]?.ToString(),
                    TotalPcs = reader[6]?.ToString(),
                    TotalWeight = reader[7]?.ToString()
                };
            }

            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = @"
Select tl.mnfhdrid, tl.dwbno, convert(varchar, dwb_date,106),
origin, destination,
(select customer_name from customer where customer_code=dd.shipper_code),
(select customer_name from customer where customer_code=dd.consignee_code),
product_code, total_pcs, actualweight,
tl.pcs, tl.weight
from tblmnfdetail tl
join dwb_data dd on tl.dwbno=dd.dwbno
where tl.MnfHdrId='" + request.ChallanNo + @"'
order by tl.dwbno";

                using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
                while (await reader.ReadAsync(cancellationToken))
                {
                    response.Lines.Add(new ChallanLineDto
                    {
                        MnfHdrId = reader[0]?.ToString(),
                        DwbNo = reader[1]?.ToString(),
                        DwbDate = reader[2]?.ToString(),
                        Origin = reader[3]?.ToString(),
                        Destination = reader[4]?.ToString(),
                        Consignor = reader[5]?.ToString(),
                        Consignee = reader[6]?.ToString(),
                        ProductCode = reader[7]?.ToString(),
                        TotalPcs = reader[8]?.ToString(),
                        TotalWeight = reader[9]?.ToString(),
                        DispatchPcs = reader[10]?.ToString(),
                        DispatchWeight = reader[11]?.ToString()
                    });
                }
            }

            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = @"
select CAST(EMPLID AS VARCHAR) +' > '+ USERNAME,
EMPLID
from EmployeeMaster
where isactive='Y'
and BRANCH='" + request.BranchCode + @"'
union
select CAST(EMPLID AS VARCHAR) +' > '+ USERNAME,
EMPLID
from EmployeeMaster
where EMPLID='" + request.UserCode + @"'
order by 1";

                using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
                while (await reader.ReadAsync(cancellationToken))
                {
                    response.Employees.Add(new EmployeeDropdownDto
                    {
                        Text = reader[0]?.ToString(),
                        Value = reader[1]?.ToString()
                    });
                }
            }

            return response;
        }
    }
}
