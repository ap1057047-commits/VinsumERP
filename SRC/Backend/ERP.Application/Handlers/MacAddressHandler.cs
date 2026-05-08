using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class MacAddressHandler : IRequestHandler<GetMacAddressQueries, MacAddressDetails>,
        IRequestHandler<MacAddressCommand, CommonResponse>,
        IRequestHandler<MacAddressUpdateCommand, CommonResponse>        
    {
        private readonly ERPContext _context;

        public MacAddressHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<MacAddressDetails> Handle(GetMacAddressQueries request, CancellationToken cancellationToken)
        {
            string sql = @"SELECT MACAddress, Description, status FROM MACAddressDetail 
        WHERE MACAddress = @MacAddress";



            var response = await _context.Database.SqlQueryRaw<MacAddressDetails>(sql, new SqlParameter("@MacAddress", request.MacAddress))
               .ToListAsync(cancellationToken);


            return response.FirstOrDefault();

        }

        
        public async Task<CommonResponse> Handle(MacAddressCommand request, CancellationToken cancellationToken)
        {
            CommonResponse response = new CommonResponse();

            try
            {


                string str = @"insert into MACAddressDetail (MACAddress,Description,status) 
                            values(@MacAddress,@Description,@Status)";


                await _context.Database.ExecuteSqlRawAsync(str,new SqlParameter[]
                {
                    new SqlParameter("@MacAddress",request.MacAddress),
                    new SqlParameter("@Description",request.MacDescription),
                    new SqlParameter("@Status",request.MacStatus)
                },cancellationToken);

                
                    response.IsSuccess = true;
                    response.Message = "MAC Details Saved Successfully";
                

            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ex.Message.ToString();
            }

            return response;
        }


        public async Task<CommonResponse> Handle(MacAddressUpdateCommand request, CancellationToken cancellationToken)
        {
            CommonResponse response = new CommonResponse();

            try
            {


                string str = @" UPDATE MACAddressDetail set Description=@Description,status= @Status where MACAddress=@MacAddress";


                await _context.Database.ExecuteSqlRawAsync(str, new SqlParameter[]
                {
                    new SqlParameter("@MacAddress",request.MacAddress),
                    new SqlParameter("@Description",request.MacDescription),
                    new SqlParameter("@Status",request.MacStatus)
                }, cancellationToken);


                response.IsSuccess = true;
                response.Message = "MAC Details Updated Successfully";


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
