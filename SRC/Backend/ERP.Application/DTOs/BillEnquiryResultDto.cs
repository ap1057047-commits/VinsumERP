namespace ERP.Application.DTOs
{
    public class BillEnquiryResultDto
    {
        public string Dkt_No { get; set; }
        public string Dkt_date { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string CNor_Name { get; set; }
        public string CNee_Name { get; set; }
        public string ACTUALWEIGHT { get; set; }
        public string CHARGABLE_WEIGHT { get; set; }
    }
}
