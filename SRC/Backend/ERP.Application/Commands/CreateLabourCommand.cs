using ERP.Application.DTOs;

namespace ERP.Application.Commands
{
    public class CreateLabourCommand
    {
        public HrmLabourMastDto LabourDto { get; set; }
        public string UserCode { get; set; } // AudUser
    }
}
