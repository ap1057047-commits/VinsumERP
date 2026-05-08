using System;

namespace ERP.Application.DTOs
{
    public class UpdateHolidayDto
    {
        public int DivCode { get; set; }
        public string NewHolidayName { get; set; }
        public DateTime NewEventDate { get; set; }
        public string NewColor { get; set; }
        public string OldHolidayName { get; set; }
        public DateTime OldEventDate { get; set; }
        public string User { get; set; }
    }
}
