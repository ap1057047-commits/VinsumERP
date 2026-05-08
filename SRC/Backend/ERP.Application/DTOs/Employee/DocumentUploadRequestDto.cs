using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace ERP.Application.DTOs.Employee
{
    public class DocumentUploadRequestDto
    {
        [Required]
        public string EmplId { get; set; } = string.Empty;

        [Required]
        public string DivCode { get; set; } = string.Empty;

        [Required]
        public string DocId { get; set; } = string.Empty;

        public IFormFile? File { get; set; }
    }
}
