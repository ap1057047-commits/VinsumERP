using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

public class GetKamEmployeesHandler
    : IRequestHandler<GetKamEmployeesQuery, List<EmployeeOptionDto>>
{
    private readonly ERPContext _db;

    public GetKamEmployeesHandler(ERPContext db)
    {
        _db = db;
    }

    public async Task<List<EmployeeOptionDto>> Handle(
        GetKamEmployeesQuery request,
        CancellationToken ct)
    {
        const string sql = @"
            SELECT 
                CAST(EMPLID AS VARCHAR) AS Emplid,
                USERNAME AS UserName
            FROM EMPLOYEEMASTER
            WHERE ISACTIVE = 'Y'
            ORDER BY EMPLID";

        return await _db.Database
            .SqlQueryRaw<EmployeeOptionDto>(sql)
            .ToListAsync(ct);
    }
}
