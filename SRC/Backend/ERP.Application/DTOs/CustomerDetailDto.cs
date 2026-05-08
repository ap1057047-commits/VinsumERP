namespace ERP.Application.DTOs
{
    public class CustomerDetailDto
    {
        public int CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public string Type { get; set; }

        public string PanNumber { get; set; }
        public string GstNumber { get; set; }

        public string Address { get; set; }
        public string Country { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public decimal? PinCode { get; set; }

        public string Email { get; set; }
        public decimal? MobileNo { get; set; }

        public string IsActive { get; set; }

        public string ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
    }
}
