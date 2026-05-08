using ERP.Application.Commands;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace ERP.Application.Handlers
{
    public class UpdateFleetxAddressCommandHandler
        : IRequestHandler<UpdateFleetxAddressCommand, string>
    {
        private readonly ERPContext _context;
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;

        public UpdateFleetxAddressCommandHandler(
            ERPContext context,
            HttpClient httpClient,
            IConfiguration config)
        {
            _context = context;
            _httpClient = httpClient;
            _config = config;
        }

        public async Task<string> Handle(
            UpdateFleetxAddressCommand command,
            CancellationToken cancellationToken)
        {
            var r = command.Request;

            var id = await _context.Database
                .SqlQueryRaw<int>(
                    @"SELECT ID 
                      FROM mast_AddressBook_Fleetx 
                      WHERE BRANCH_CODE = {0}",
                    r.BranchCode
                )
                .FirstOrDefaultAsync(cancellationToken);

            if (id == 0)
                return "Record not found";

            var parts = r.LatLong.Split(',');
            var latitude = double.Parse(parts[0]);
            var longitude = double.Parse(parts[1]);

            var fleetxPayload = new
            {
                id,
                name = r.BranchCode,
                address = r.Address,
                radius = r.Radius,
                addressBookType = r.AddressBookType,
                addressBookCategory = r.AddressBookCategory,
                areaType = "CIRCLE",
                latitude,
                longitude
            };

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    _config["Fleetx:AccessToken"]
                );

            var content = new StringContent(
                JsonSerializer.Serialize(fleetxPayload),
                Encoding.UTF8,
                "application/json"
            );

            var response = await _httpClient.PutAsync(
                _config["Fleetx:BaseUrl"],
                content,
                cancellationToken
            );

            if (!response.IsSuccessStatusCode)
                return "Failed";

            await _context.Database.ExecuteSqlRawAsync(@"
                INSERT INTO mast_AddressBook_Fleetx_History
                SELECT *
                FROM mast_AddressBook_Fleetx
                WHERE ID = {0}
                  AND BRANCH_CODE = {1}",
                id,
                r.BranchCode,
                cancellationToken
            );

            await _context.Database.ExecuteSqlRawAsync(@"
                UPDATE mast_AddressBook_Fleetx
                SET
                    ADDRESS = {0},
                    RADIUS = {1},
                    ADRESSBOOK_TYPE = {2},
                    ADRESSBOOK_CAT = {3},
                    LATTITUDE = {4},
                    LONGITUDE = {5},
                    MODIFIED_BY = {6},
                    MODIFIED_ON = GETDATE()
                WHERE ID = {7}
                  AND BRANCH_CODE = {8}",
                r.Address,
                r.Radius,
                r.AddressBookType,
                r.AddressBookCategory,
                latitude,
                longitude,
                r.UserCode,
                id,
                r.BranchCode,
                cancellationToken
            );

            await _context.Database.ExecuteSqlRawAsync(@"
                UPDATE BRANCH_MASTER
                SET LATTITUDE = {0},
                    LONGITUDE = {1}
                WHERE BRANCH_CODE = {2}",
                latitude,
                longitude,
                r.BranchCode,
                cancellationToken
            );

            return "Success";
        }
    }
}
