using System;

namespace ERP.Application.DTOs
{
    public class HolidayMasterDto
    {
        public string HolidayName { get; set; }
        public DateTime EventDate { get; set; }
        public string EColor { get; set; }
        public string ZoneCode { get; set; }
        public int DivCode { get; set; }
        public string HolidayType { get; set; }
        public DateTime PeriodFrom { get; set; }
        public DateTime PeriodTo { get; set; }
        public string EffectiveStatus { get; set; }
        public string AudUser { get; set; }
        public DateTime AudDate { get; set; }
    }
}
