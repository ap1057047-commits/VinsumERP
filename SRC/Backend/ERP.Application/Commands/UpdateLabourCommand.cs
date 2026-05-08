using ERP.Application.DTOs;


namespace ERP.Application.Commands
{
    public class UpdateLabourCommand
    {
        public HrmLabourMastDto LabourDto { get; set; }
        public string UserCode { get; set; }
    }
}
