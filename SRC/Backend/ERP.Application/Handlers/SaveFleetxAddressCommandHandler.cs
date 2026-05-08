using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace ERP.Application.Handlers
{
    public class SaveFleetxAddressCommandHandler
        : IRequestHandler<SaveFleetxAddressCommand, string>
    {
        private readonly ERPContext _context;
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;

        public SaveFleetxAddressCommandHandler(
            ERPContext context,
            HttpClient httpClient,
            IConfiguration config)
        {
            _context = context;
            _httpClient = httpClient;
            _config = config;
        }

        public async Task<string> Handle(
            SaveFleetxAddressCommand command,
            CancellationToken cancellationToken)
        {
            var r = command.Request;

            var parts = r.LatLong.Split(',');
            var latitude = double.Parse(parts[0]);
            var longitude = double.Parse(parts[1]);

            var fleetxPayload = new
            {
                name = r.BranchCode,
                address = r.Address,
                radius = r.Radius,
                addressBookType = r.AddressBookType,
                addressBookCategory = r.AddressBookCategory,
                areaType = "CIRCLE",
                latitude,
                longitude,
                code = r.BranchCode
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

            var response = await _httpClient.PostAsync(
                _config["Fleetx:BaseUrl"],
                content,
                cancellationToken
            );

            if (!response.IsSuccessStatusCode)
                return "Failed";

            var json = await response.Content.ReadAsStringAsync(cancellationToken);

            var ret = JsonSerializer.Deserialize<ResponseFleetxAddressBook>(
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            if (ret == null)
                return "Failed";

            await _context.Database.ExecuteSqlRawAsync(@"
                INSERT INTO mast_AddressBook_Fleetx
                (
                    ID, BRANCH_CODE, ADDRESS, RADIUS,
                    ADRESSBOOK_TYPE, ADRESSBOOK_CAT,
                    AREA_TYPE, LATTITUDE, LONGITUDE, CODE,
                    CREATED_ON, CREATED_BY, ACTIVE_STATUS
                )
                VALUES
                (
                    {0},{1},{2},{3},
                    {4},{5},
                    {6},{7},{8},{9},
                    GETDATE(),{10},{11}
                )",
                ret.id,
                ret.name,
                ret.address,
                ret.radius,
                ret.addressBookType,
                ret.addressBookCategory,
                ret.areaType,
                ret.latitude,
                ret.longitude,
                ret.code,
                r.UserCode,
                ret.enabled,
                cancellationToken
            );

            await _context.Database.ExecuteSqlRawAsync(@"
                UPDATE BRANCH_MASTER
                SET LATTITUDE={0}, LONGITUDE={1}
                WHERE BRANCH_CODE={2}",
                latitude,
                longitude,
                r.BranchCode,
                cancellationToken
            );

            return "Success";
        }
    }
}
