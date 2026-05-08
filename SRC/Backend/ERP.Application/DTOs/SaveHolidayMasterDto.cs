using System;

namespace ERP.Application.DTOs
{
    public class SaveHolidayMasterDto
    {
        public int DivCode { get; set; }
        public string HolidayName { get; set; }
        public DateTime EventDate { get; set; }
        public string BranchCode { get; set; }
        public string Color { get; set; }
        public string User { get; set; }
    }
}
