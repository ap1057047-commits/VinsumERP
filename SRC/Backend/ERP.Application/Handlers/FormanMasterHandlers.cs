using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace ERP.Application.Handlers
{
    public class FormanMasterHandlers : IRequestHandler<GetAllForemenQuery, List<ForemanDetails>>,
        IRequestHandler<GetForemenDetailsByIdQuery, ForemanDetails>,
        IRequestHandler<FormanMasterCommands, CommonResponse>
    {


        private readonly ERPContext _context;

        public FormanMasterHandlers(ERPContext context)
        {
            _context = context;
        }
        public async Task<List<ForemanDetails>> Handle(GetAllForemenQuery request, CancellationToken ct)
        {
            try
            {

                var sql = @"Select ID AS ForemanId,FOREMAN_NAME AS ForemanName,FATHER_NAME AS FatherName,CONVERT(varchar,F.DOB,106) AS DateOfBirth,MOBILE_NO AS MobileNo,
                    cast(AADHAR_NO as varchar(20)) AS AadharNo,F.CARD_NO_LAST_4DIGIT AS HappayCardNo,cast( AC_NO as varchar(max)) AS AcNo,IFSC_CODE AS IfscCode,NAME_IN_BANK AS NameInBank,DL_No AS DrivingLiscenceNo,
                    CONVERT(varchar,F.DL_Issue_Date,106)  AS DrivingLiscenceIssueDate,CONVERT(varchar,F.DL_Valid_Upto,106)   AS DrivingLiscenceValidUpto,CASE WHEN F.ISACTIVE ='Y' THEN 'YES' ELSE 'NO' END  AS Active
                    From FT_FOREMAN_MST F  ORDER BY 1";



                return await _context.Database
                          .SqlQueryRaw<ForemanDetails>(sql)
                          .ToListAsync(ct);




            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<ForemanDetails> Handle(GetForemenDetailsByIdQuery request, CancellationToken ct)
        {
            try
            {

                var sql = @"Select ID AS ForemanId,FOREMAN_NAME AS ForemanName,FATHER_NAME AS FatherName,CONVERT(varchar,F.DOB,106) AS DateOfBirth,MOBILE_NO AS MobileNo,
                    cast(AADHAR_NO as varchar(20)) AS AadharNo,F.CARD_NO_LAST_4DIGIT AS HappayCardNo,cast( AC_NO as varchar(max)) AS AcNo,IFSC_CODE AS IfscCode,NAME_IN_BANK AS NameInBank,DL_No AS DrivingLiscenceNo,
                    CONVERT(varchar,F.DL_Issue_Date,106)  AS DrivingLiscenceIssueDate,CONVERT(varchar,F.DL_Valid_Upto,106)   AS DrivingLiscenceValidUpto,CASE WHEN F.ISACTIVE ='Y' THEN 'YES' ELSE 'NO' END  AS Active
                    From FT_FOREMAN_MST F WHERE ISACTIVE !='N' AND F.ID=@FormaniId ORDER BY 1";



                var result = await _context.Database
                          .SqlQueryRaw<ForemanDetails>(sql, new SqlParameter("@FormaniId", request.forManId))
                          .ToListAsync(ct);

                return result.FirstOrDefault();


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public async Task<CommonResponse> Handle(FormanMasterCommands request, CancellationToken cancellationToken)
        {

            CommonResponse response = new CommonResponse();

            try
            {

                using (var conn = _context.Database.GetDbConnection())
                {
                    var cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "usp_CreateUpdateForemanDetails";

                    // Adding Parameters
                    cmd.Parameters.Add(new SqlParameter("@IP_FormantId", request.IpFormantId));
                    cmd.Parameters.Add(new SqlParameter("@FormanName", request.FormanName ));
                    cmd.Parameters.Add(new SqlParameter("@FormanFatherName", request.FormanFatherName ));
                    cmd.Parameters.Add(new SqlParameter("@FormanDOB", request.FormanDob));
                    cmd.Parameters.Add(new SqlParameter("@MobileNumber", request.MobileNumber ));
                    cmd.Parameters.Add(new SqlParameter("@FormanPANName", request.FormanPanName ));
                    cmd.Parameters.Add(new SqlParameter("@PANNumber", request.PanNumber ));
                    cmd.Parameters.Add(new SqlParameter("@CardLastFourDigits", request.CardLastFourDigits ));
                    cmd.Parameters.Add(new SqlParameter("@AADHARNumber", request.AadharNumber ));
                    cmd.Parameters.Add(new SqlParameter("@AccountNumber", request.AccountNumber ));
                    cmd.Parameters.Add(new SqlParameter("@IFSCCode", request.IfscCode ));
                    cmd.Parameters.Add(new SqlParameter("@BankName", request.BankName ));
                    cmd.Parameters.Add(new SqlParameter("@FormanAddress", request.FormanAddress ));
                    cmd.Parameters.Add(new SqlParameter("@IP_IsActive", request.IpIsActive));
                    cmd.Parameters.Add(new SqlParameter("@DriverLicsenseNumber", request.DriverLicenseNumber ));
                    cmd.Parameters.Add(new SqlParameter("@DriverLicsenseIssueDate", request.DriverLicenseIssueDate));
                    cmd.Parameters.Add(new SqlParameter("@DriverLicsenseValidUpto", request.DriverLicenseValidUpto));
                    cmd.Parameters.Add(new SqlParameter("@IssueAuthority", request.IssueAuthority ));
                    cmd.Parameters.Add(new SqlParameter("@FileUpload", request.FileUpload ));
                    cmd.Parameters.Add(new SqlParameter("@LoginUser", request.LoginUser ));

                    await conn.OpenAsync(cancellationToken);

                    // Executes the SP and checks if the 'Success' column returned 1
                    var result = await cmd.ExecuteScalarAsync(cancellationToken);

                    response.IsSuccess = true;
                    if (request.IpFormantId == 0)
                    {
                        response.Message = "Forman Data CreatedSuccessfully";
                    }
                    else
                    {
                        response.Message = "Forman Details Updated Successfully";
                    }
                }
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ex.Message.ToString();
            }

            return response;
        }
                
    }
}
