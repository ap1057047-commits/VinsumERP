using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;

namespace ERP.Application.Handlers
{
    public class SendRequirementEmailCommandHandler
    {
        private readonly GetZonalHeadEmailQueryHandler _zonalHeadEmailHandler;
        private readonly IConfiguration _configuration;

        public SendRequirementEmailCommandHandler(
            GetZonalHeadEmailQueryHandler zonalHeadEmailHandler,
            IConfiguration configuration)
        {
            _zonalHeadEmailHandler = zonalHeadEmailHandler;
            _configuration = configuration;
        }

        public async Task<ApiResponseDto<string>> Handle(SendRequirementEmailCommand command)
        {
            try
            {
                string htmlBody = $@"<html>
                                <body>
                                    <table cellpadding='3' cellspacing='0' style='font-size:11pt;font-family:Calibri;'>
                                        <tr>
                                            <td>
                                                <b><u>Requirement Request Details</u></b>
                                                <br/><br/>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                Requirement: <b>{command.Requirement}</b>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                Reason Of Requirement: <b>{command.ReasonRequirement}</b>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                Requested By: <b>{command.RequestRaisedBy}</b>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                Branch: <b>{command.Branch}</b>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                Zone: <b>{command.Zone}</b>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td><br/>
                                                <br/>
                                                With Regards,<br/>
                                                IT Team
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <b>Important: This is a system-generated email, please don't reply to this email</b>
                                            </td>
                                        </tr>
                                    </table>
                                    <br/><br/>
                                </body>
                        </html>";

                // Get zonal head email
                var zonalHeadQuery = new GetZonalHeadEmailQuery { BranchCode = command.BranchCode };
                var zonalHeadEmailResult = await _zonalHeadEmailHandler.Handle(zonalHeadQuery);

                string toEmail = "";
                string ccEmail = "";

                if (zonalHeadEmailResult.Success && !string.IsNullOrWhiteSpace(zonalHeadEmailResult.Data))
                {
                    toEmail = zonalHeadEmailResult.Data;
                    ccEmail = "admin2.team@vinsumaxpress.com,team.admin@vinsumaxpress.com";
                }
                else
                {
                    toEmail = "admin2.team@vinsumaxpress.com,team.admin@vinsumaxpress.com";
                }

                // Send email
                await SendEmailAsync(
                    "webadmin@vinsumaxpress.com",
                    toEmail,
                    ccEmail,
                    "kalpajyoti.das@vinsumaxpress.com",
                    $"Admin Requirement Request - {command.Requirement}",
                    htmlBody
                );

                return new ApiResponseDto<string>
                {
                    Success = true,
                    Message = "Email sent successfully."
                };
            }
            catch (Exception ex)
            {
                return new ApiResponseDto<string>
                {
                    Success = false,
                    Message = $"Error sending email: {ex.Message}"
                };
            }
        }

        private async Task SendEmailAsync(string from, string to, string cc, string bcc, string subject, string body)
        {
            var smtpHost = _configuration["Email:SmtpHost"];
            var smtpPort = int.Parse(_configuration["Email:SmtpPort"]);
            var smtpUser = _configuration["Email:SmtpUser"];
            var smtpPassword = _configuration["Email:SmtpPassword"];
            var enableSsl = bool.Parse(_configuration["Email:EnableSsl"]);

            using (var client = new SmtpClient(smtpHost, smtpPort))
            {
                client.EnableSsl = enableSsl;
                client.Credentials = new NetworkCredential(smtpUser, smtpPassword);

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(from),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };

                // Add To recipients
                foreach (var email in to.Split(','))
                {
                    if (!string.IsNullOrWhiteSpace(email))
                    {
                        mailMessage.To.Add(email.Trim());
                    }
                }

                // Add CC recipients
                if (!string.IsNullOrWhiteSpace(cc))
                {
                    foreach (var email in cc.Split(','))
                    {
                        if (!string.IsNullOrWhiteSpace(email))
                        {
                            mailMessage.CC.Add(email.Trim());
                        }
                    }
                }

                // Add BCC recipients
                if (!string.IsNullOrWhiteSpace(bcc))
                {
                    foreach (var email in bcc.Split(','))
                    {
                        if (!string.IsNullOrWhiteSpace(email))
                        {
                            mailMessage.Bcc.Add(email.Trim());
                        }
                    }
                }

                await client.SendMailAsync(mailMessage);
            }
        }
    }
}