namespace ERP.Application.DTOs
{
    public class CustomerMasterInitDto
    {
        public List<BranchDropDownDto> Branches { get; set; } = new();
        public List<CustomerOptionDto> Customers { get; set; } = new();
        public List<CountryDto> Countries { get; set; } = new();
    }

    public class BranchDropDownDto
    {
        public string BranchCode { get; set; }
        public string BranchName { get; set; }
    }

    public class CustomerOptionDto
    {
        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public string VAL { get; set; }
        public string TEXT { get; set; }
    }

    public class CountryDto
    {
        public string CountryCode { get; set; }
        public string CountryName { get; set; }
    }
}
