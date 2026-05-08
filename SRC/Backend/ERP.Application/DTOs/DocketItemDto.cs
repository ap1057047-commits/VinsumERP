namespace ERP.Application.DTOs
{
    public class DocketItemDto
    {
        public long DwbNo { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string Consignor { get; set; }
        public string Consignee { get; set; }
        public long TotalPieces { get; set; }
        public decimal ActualWeight { get; set; }
    }

    public class SearchDocketResult
    {
        public bool IsValid { get; set; } = true;
        public string Message { get; set; }
        public string ConsigneeCode { get; set; }
        public List<DocketItemDto> Dockets { get; set; } = new List<DocketItemDto>();
        public bool ShouldDisableDate { get; set; }
        public bool ShouldEnableSave { get; set; }
    }
}
