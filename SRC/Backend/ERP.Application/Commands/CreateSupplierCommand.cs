using ERP.Application.DTOs;

namespace ERP.Application.Commands
{
    public class CreateSupplierCommand
    {
        public SupplierMasterDto SupplierMaster { get; set; }
        public List<SupplierServiceDto> SupplierServices { get; set; }
        public string UserCode { get; set; }
        public string BranchCode { get; set; }
    }
}
