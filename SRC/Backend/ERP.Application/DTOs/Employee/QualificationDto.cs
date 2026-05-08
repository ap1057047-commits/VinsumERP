using Microsoft.AspNetCore.Http;


namespace ERP.Application.DTOs.Employee
{

    public class QualificationDto
    {
        public string QulId { get; set; }           // Existing qualification ID
        public string NewQulId { get; set; }        // For new qualification insert
        public string BoardId { get; set; }
        public string PassedYear { get; set; }
        public string Rank { get; set; }
        public string Marks { get; set; }

        // File upload
        public IFormFile? ProfileFile { get; set; }  // For uploaded document
        public string? DocName { get; set; }         // File name (optional)
    }
}
