using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Text.Json;

namespace ERP.Application.Handlers
{
    public class CancelEInvoiceCommandHandler : IRequestHandler<CancelEInvoiceCommand, ApiResponseDto<object>>
    {
        private readonly ERPContext _context;
        private readonly HttpClient _httpClient;

        public CancelEInvoiceCommandHandler(
            ERPContext context,
            HttpClient httpClient)
        {
            _context = context;
            _httpClient = httpClient;
        }

        public async Task<ApiResponseDto<object>> Handle(
            CancelEInvoiceCommand request,
            CancellationToken cancellationToken)
        {
            using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                var allowedUsers = new HashSet<string>
                {
                    "1214","60890","1018","1560","61215","2033","1079"
                };

                if (!allowedUsers.Contains(request.UserCode))
                    return Fail("Validation: You are not Authorized to Cancel E-Invoice");

                if (request.Type == "BILL")
                {
                    if (await ExistsAsync(
                        "SELECT 1 FROM PaymentAdjustment WHERE GroupInvNumber=@no",
                        request.GroupInvoiceNumber))
                        return Fail($"Payment Adjustment Initiated, you can't Cancel Invoice No. {request.GroupInvoiceNumber} !");

                    if (await ExistsAsync(
                        "SELECT 1 FROM fin_gl_trans_lines WHERE doc_type='bill' AND doc_ref=@no",
                        request.GroupInvoiceNumber))
                        return Fail($"Voucher Initiated, you can't Cancel Invoice No. {request.GroupInvoiceNumber} !");

                    if (!await ExistsAsync(
                        "SELECT 1 FROM BILLHEADER_EINVOICE WHERE GroupInvNumber=@no",
                        request.GroupInvoiceNumber))
                        return Fail($"E-Invoice Not yet created for this bill No. {request.GroupInvoiceNumber} !");
                }

                // 3️⃣ CREDIT NOTE validation
                if (request.Type == "CREDITNOTE")
                {
                    if (!await ExistsAsync(
                        "SELECT 1 FROM CreditNote_Header WHERE CreditNote_No=@no",
                        request.GroupInvoiceNumber))
                        return Fail("Validation Credit Note Not Found !!");
                }

                var einvoice = await _context.Database
                    .SqlQueryRaw<(string SellerGSTIN, string IRN)>(
                        @"SELECT SellerGSTIN, IRN 
                      FROM BILLHEADER_EINVOICE 
                      WHERE GroupInvNumber=@no",
                        new SqlParameter("@no", request.GroupInvoiceNumber))
                    .FirstOrDefaultAsync(cancellationToken);

                if (string.IsNullOrEmpty(einvoice.IRN))
                    return Fail("Validation :- Not Done !");

                var apiUrl = request.Type == "BILL"
                    ? "http://VinsumEinvoiceAPI.vinsumaxpress.com/api/EInvoice/CancelEinvoice"
                    : "http://VinsumEinvoiceAPI.vinsumaxpress.com/api/EInvoice/CancelEinvoiceCR";

                var payload = new GenerateEInvoiceRequestDto
                {
                    GroupInvoiceNumber = new List<long>
                    {
                        long.Parse(request.GroupInvoiceNumber)
                    }
                };

                var httpResponse = await _httpClient.PostAsync(
                                    apiUrl,
                                    new StringContent(
                                        JsonSerializer.Serialize(payload),
                                        Encoding.UTF8,
                                        "application/json"
                                    ),
                                    cancellationToken);

                if (!httpResponse.IsSuccessStatusCode)
                    return Fail("Validation :- Not Done !");

                var json = await httpResponse.Content.ReadAsStringAsync(cancellationToken);

                var apiResult = JsonSerializer.Deserialize<GenerateEInvoiceResponseDto>(
                    json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }
                );

                if (apiResult?.PayLoad == null || apiResult.PayLoad.Any(x => !x.EInvoiceStatus))
                {
                    return Fail("Validation :- Not Done ! ");
                }

                if (request.Type == "BILL")
                {
                    await _context.Database.ExecuteSqlRawAsync(
                        @"UPDATE BILLHEADER_EINVOICE 
                      SET Cancel_By=@user 
                      WHERE GroupInvNumber=@no",
                        new SqlParameter("@user", request.UserCode),
                        new SqlParameter("@no", request.GroupInvoiceNumber));

                    await _context.Database.ExecuteSqlRawAsync(
                        @"UPDATE BillHeader 
                      SET ModifiedBy=@user 
                      WHERE VoucherNo IS NULL 
                        AND CBS_No IS NULL 
                        AND GroupInvNumber=@no 
                        AND Invoice_Type='R'",
                        new SqlParameter("@user", request.UserCode),
                        new SqlParameter("@no", request.GroupInvoiceNumber));
                }
                else
                {
                    await _context.Database.ExecuteSqlRawAsync(
                        @"UPDATE CreditNote_Header 
                      SET ModifiedBy=@user 
                      WHERE CreditNote_No=@no",
                        new SqlParameter("@user", request.UserCode),
                        new SqlParameter("@no", request.GroupInvoiceNumber));
                }

                await transaction.CommitAsync(cancellationToken);

                return new ApiResponseDto<object>
                {
                    Success = true,
                    Message = "E-Invoice Successfully Cancel !!!"
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);

                var msg = ex.Message
                    .Replace("'", "")
                    .Replace("\"", "'")
                    .Replace("\r", "\\r")
                    .Replace("\n", "\\n");

                return Fail(msg);
            }
        }

        private async Task<bool> ExistsAsync(string sql, string value)
        {
            var count = await _context.Database
                .SqlQueryRaw<int>(sql, new SqlParameter("@no", value))
                .SingleAsync();

            return count > 0;
        }

        private static ApiResponseDto<object> Fail(string msg) =>
            new() { Success = false, Message = msg };
    }
}
