using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class GetRentIdsHandler : IRequestHandler<GetRentIdsQuery, List<RentIdOption>>
    {
        private readonly ERPContext _context;

        public GetRentIdsHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<RentIdOption>> Handle(GetRentIdsQuery request, CancellationToken cancellationToken)
        {
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen)
            {
                await connection.OpenAsync(cancellationToken);
            }

            try
            {
                var sql = "SELECT RentAgreementId FROM RentDetailsMaster WHERE branchcode = @branch";
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.Parameters.Add(new SqlParameter("@branch", request.Branch ?? string.Empty));

                    var dt = new DataTable();
                    using (var adapter = new SqlDataAdapter((SqlCommand)cmd))
                    {
                        adapter.Fill(dt);
                    }

                    var list = new List<RentIdOption> { new RentIdOption { Value = "New", Label = "Add New" } };
                    foreach (DataRow r in dt.Rows)
                    {
                        var id = r[0]?.ToString();
                        list.Add(new RentIdOption { Value = id, Label = id });
                    }
                    return list;
                }
            }
            finally
            {
                if (!wasOpen && connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }
    }

    public class GetAgreementBranchesHandler : IRequestHandler<GetAgreementBranchesQuery, List<string>>
    {
        private readonly ERPContext _context;

        public GetAgreementBranchesHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<string>> Handle(GetAgreementBranchesQuery request, CancellationToken cancellationToken)
        {
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen)
            {
                await connection.OpenAsync(cancellationToken);
            }

            try
            {
                var sql = "SELECT Branch_Code FROM Branch_Master WHERE IsActive='Y' ORDER BY Branch_Code";
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = sql;

                    var dt = new DataTable();
                    using (var adapter = new SqlDataAdapter((SqlCommand)cmd))
                    {
                        adapter.Fill(dt);
                    }

                    var list = new List<string>();
                    foreach (DataRow r in dt.Rows)
                    {
                        list.Add(r[0]?.ToString());
                    }
                    return list;
                }
            }
            finally
            {
                if (!wasOpen && connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }
    }

    public class GetFinancialYearsHandler : IRequestHandler<GetFinancialYearsQuery, List<FinancialYearOption>>
    {
        private readonly ERPContext _context;

        public GetFinancialYearsHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<FinancialYearOption>> Handle(GetFinancialYearsQuery request, CancellationToken cancellationToken)
        {
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen)
            {
                await connection.OpenAsync(cancellationToken);
            }

            try
            {
                var sql = "select FINANCIAL_YEAR text, concat(convert(varchar,FINANCIAL_YEAR),'|',convert(varchar,YEAR_START_DATE,106),'|',convert(varchar,YEAR_END_DATE,106)) value from fin_gl_periods where YEAR_STATUS='Open' order by FINANCIAL_YEAR desc";
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = sql;

                    var dt = new DataTable();
                    using (var adapter = new SqlDataAdapter((SqlCommand)cmd))
                    {
                        adapter.Fill(dt);
                    }

                    var list = new List<FinancialYearOption>();
                    foreach (DataRow r in dt.Rows)
                    {
                        list.Add(new FinancialYearOption
                        {
                            Text = r["text"]?.ToString(),
                            Value = r["value"]?.ToString()
                        });
                    }
                    return list;
                }
            }
            finally
            {
                if (!wasOpen && connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }
    }

    public class GetAgreementBranchAddressHandler : IRequestHandler<GetAgreementBranchAddressQuery, List<Dictionary<string, object>>>
    {
        private readonly ERPContext _context;

        public GetAgreementBranchAddressHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<Dictionary<string, object>>> Handle(GetAgreementBranchAddressQuery request, CancellationToken cancellationToken)
        {
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen)
            {
                await connection.OpenAsync(cancellationToken);
            }

            try
            {
                var sql = "select branch_code,branch_address from [dbo].[branch_master] where branch_code=@branch and isactive='Y'";
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.Parameters.Add(new SqlParameter("@branch", request.Branch ?? string.Empty));

                    var dt = new DataTable();
                    using (var adapter = new SqlDataAdapter((SqlCommand)cmd))
                    {
                        adapter.Fill(dt);
                    }

                    var list = new List<Dictionary<string, object>>();
                    foreach (DataRow r in dt.Rows)
                    {
                        var obj = new Dictionary<string, object>();
                        foreach (DataColumn c in dt.Columns) obj[c.ColumnName] = r[c.ColumnName];
                        list.Add(obj);
                    }
                    return list;
                }
            }
            finally
            {
                if (!wasOpen && connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }
    }

    public class SearchOwnerHandler : IRequestHandler<SearchOwnerQuery, List<string>>
    {
        private readonly ERPContext _context;

        public SearchOwnerHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<string>> Handle(SearchOwnerQuery request, CancellationToken cancellationToken)
        {
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen)
            {
                await connection.OpenAsync(cancellationToken);
            }

            try
            {
                var term = request.SearchTerm ?? string.Empty;
                var sql = @"select cost_code,cost_code+'>'+cost_code_desc+'>'+branch_code+'>'+convert(varchar,cost_code_id) cost_code_desc from fin_cost_code_mast
                            where (status='Active' or cost_code='103306') and branch_code=@branch and (cost_code_desc like @term or cost_code like @term) and cost_code_id in (select cost_code_id from fin_cost_code_type where status='Active' and cost_code_id=7) order by cost_code_desc";
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.Parameters.Add(new SqlParameter("@branch", request.Branch ?? string.Empty));
                    cmd.Parameters.Add(new SqlParameter("@term", "%" + term + "%"));

                    var dt = new DataTable();
                    using (var adapter = new SqlDataAdapter((SqlCommand)cmd))
                    {
                        adapter.Fill(dt);
                    }

                    var list = new List<string>();
                    foreach (DataRow r in dt.Rows) list.Add(r["cost_code_desc"].ToString());
                    return list;
                }
            }
            finally
            {
                if (!wasOpen && connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }
    }

    public class GetRentDetailHandler : IRequestHandler<GetRentDetailQuery, List<Dictionary<string, object>>>
    {
        private readonly ERPContext _context;

        public GetRentDetailHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<Dictionary<string, object>>> Handle(GetRentDetailQuery request, CancellationToken cancellationToken)
        {
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen)
            {
                await connection.OpenAsync(cancellationToken);
            }

            try
            {
                var sql = "select top 1 * from RentDetails where RentAgreementId = @rentId";
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.Parameters.Add(new SqlParameter("@rentId", request.RentId));

                    var dt = new DataTable();
                    using (var adapter = new SqlDataAdapter((SqlCommand)cmd))
                    {
                        adapter.Fill(dt);
                    }

                    var list = new List<Dictionary<string, object>>();
                    foreach (DataRow r in dt.Rows)
                    {
                        var obj = new Dictionary<string, object>();
                        foreach (DataColumn c in dt.Columns) obj[c.ColumnName] = r[c.ColumnName];
                        list.Add(obj);
                    }
                    return list;
                }
            }
            finally
            {
                if (!wasOpen && connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }
    }

    public class SaveRentHandler : IRequestHandler<SaveRentCommand, SaveRentResponse>
    {
        private readonly ERPContext _context;

        public SaveRentHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<SaveRentResponse> Handle(SaveRentCommand request, CancellationToken cancellationToken)
        {
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen)
            {
                await connection.OpenAsync(cancellationToken);
            }

            try
            {
                // Owner may be passed as "code>name" or separately
                string ownerCode = request.OwnerCode ?? string.Empty;
                string ownerName = request.OwnerName ?? string.Empty;
                if (string.IsNullOrWhiteSpace(ownerCode) || string.IsNullOrWhiteSpace(ownerName))
                {
                    if (!string.IsNullOrWhiteSpace(request.Owner))
                    {
                        var parts = request.Owner.Split('>');
                        if (parts.Length >= 2)
                        {
                            ownerCode = parts[0].Trim();
                            ownerName = parts[1].Trim();
                        }
                        else
                        {
                            throw new InvalidOperationException("Owner should be in 'code>name' format or provide OwnerCode and OwnerName");
                        }
                    }
                }

                // Parse financial year (support value like "2025|..." or just year)
                var finYear = request.FinancialYear.Split('|')[0];

                // If new record requested
                if (string.IsNullOrWhiteSpace(request.RentAgreementId) || request.RentAgreementId == "New")
                {
                    // generate new RentAgreementId similar to legacy code
                    var prefix = finYear + "1";
                    var format = prefix + "000";
                    string newRentId = null;
                    using (var cmd = connection.CreateCommand())
                    {
                        cmd.CommandText = $@"SELECT ISNULL(MAX(ISNULL(RentAgreementId,{format})),{format})+1 RentAgreementId FROM RentDetails WHERE RentAgreementId LIKE @prefix + '%' AND branchcode=@branch";
                        cmd.Parameters.Add(new SqlParameter("@prefix", prefix));
                        cmd.Parameters.Add(new SqlParameter("@branch", request.BranchCode ?? string.Empty));

                        var rdr = await cmd.ExecuteScalarAsync(cancellationToken);
                        if (rdr != null) newRentId = rdr.ToString();
                    }

                    // call stored procedure spRentDetail to insert
                    using (var cmd = connection.CreateCommand())
                    {
                        cmd.CommandText = "spRentDetail";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@RentAgreementId", newRentId));
                        cmd.Parameters.Add(new SqlParameter("@FIANANCIAL_YEAR", finYear));
                        cmd.Parameters.Add(new SqlParameter("@BranchCode", request.BranchCode ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@BranchAddress", request.BranchAddress ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@OwnerCode", ownerCode));
                        cmd.Parameters.Add(new SqlParameter("@OwnerName", ownerName));
                        cmd.Parameters.Add(new SqlParameter("@FromDate", request.FromDate ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@ToDate", request.ToDate ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@AgreementRentAmount", request.AgreementRentAmount ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@amount", request.AdvanceAmount ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@AdvanceAmount", request.AdvanceAmount ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@SecurityDepositAmount", request.SecurityDepositAmount ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@status", request.Status ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@CreatedBy", request.CreatedBy ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@RENTTYPE", request.RentType ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@AREA", request.Area ?? string.Empty));
                        await cmd.ExecuteNonQueryAsync(cancellationToken);
                    }

                    return new SaveRentResponse
                    {
                        Success = true,
                        Message = "Rent agreement created",
                        RentId = newRentId
                    };
                }
                else
                {
                    // update existing
                    var sql = @"update RentDetails set FromDate=@FromDate,ToDate=@ToDate,AgreementRentAmount=@AgreementRentAmount,Amount=@Amount,adv_amt=@AdvanceAmount,secdep_amt=@SecurityDepositAmount,OwnerName=@OwnerName,OwnerCode=@OwnerCode,RENT_TYPE=@RentType,AREA=@Area where RentAgreementId=@RentAgreementId and branchcode=@BranchCode";
                    using (var cmd = connection.CreateCommand())
                    {
                        cmd.CommandText = sql;
                        cmd.Parameters.Add(new SqlParameter("@FromDate", request.FromDate ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@ToDate", request.ToDate ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@AgreementRentAmount", request.AgreementRentAmount ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@Amount", request.AdvanceAmount ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@AdvanceAmount", request.AdvanceAmount ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@SecurityDepositAmount", request.SecurityDepositAmount ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@OwnerName", ownerName));
                        cmd.Parameters.Add(new SqlParameter("@OwnerCode", ownerCode));
                        cmd.Parameters.Add(new SqlParameter("@RentType", request.RentType ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@Area", request.Area ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@RentAgreementId", request.RentAgreementId ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@BranchCode", request.BranchCode ?? string.Empty));

                        var affected = await cmd.ExecuteNonQueryAsync(cancellationToken);
                        if (affected > 0)
                        {
                            return new SaveRentResponse
                            {
                                Success = true,
                                Message = "Rent agreement updated"
                            };
                        }

                        throw new InvalidOperationException("No record updated. Check RentAgreementId and BranchCode.");
                    }
                }
            }
            finally
            {
                if (!wasOpen && connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }
    }
}
