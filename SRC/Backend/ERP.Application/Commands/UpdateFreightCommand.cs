using ERP.Application.DTOs;

namespace ERP.Application.Commands
{
    public class UpdateFreightCommand
    {
        public string DocketNo { get; set; }
        public string Date { get; set; }
        public string Mode { get; set; }
        public string ServiceType { get; set; }
        public string ChargeableWeight { get; set; }
        public string Rate { get; set; }
        public string Tax { get; set; }
        public int DwbId { get; set; }
        public List<ChargeUpdateDto> Charges { get; set; }
        public string UserCode { get; set; }
    }
}