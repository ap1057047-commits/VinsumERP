using ERP.Application.Commands;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace ERP.Application.Handlers
{
    public class UploadHrPolicyCommandHandler : IRequestHandler<UploadHrPolicyCommand, string>
    {
        public async Task<string> Handle(UploadHrPolicyCommand request, CancellationToken cancellationToken)
        {
            try
            {
                if (request.File == null || request.File.Length == 0)
                {
                    return "Error: Please select a file to upload!";
                }

                string fileExtension = Path.GetExtension(request.File.FileName).ToLower();

                if (fileExtension == ".pdf")
                {
                    string filename = Path.GetFileName(request.File.FileName);
                    
                    // Path: wwwroot/HRMS_Document/HRpolicy_Doc/
                    string webRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                    string savePath = Path.Combine(webRootPath, "HRMS_Document", "HRpolicy_Doc");

                    if (!Directory.Exists(savePath))
                    {
                        Directory.CreateDirectory(savePath);
                    }

                    string fullPath = Path.Combine(savePath, filename);
                    
                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        await request.File.CopyToAsync(stream, cancellationToken);
                    }

                    return "Success: File uploaded successfully!";
                }
                else
                {
                    return "Error: Only PDF files are allowed!";
                }
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }
    }
}
