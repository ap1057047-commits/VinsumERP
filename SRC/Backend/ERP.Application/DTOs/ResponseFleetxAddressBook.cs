namespace ERP.Application.DTOs
{
    public class ResponseFleetxAddressBook
    {
        public int id { get; set; }
        public string name { get; set; }
        public string address { get; set; }
        public int radius { get; set; }
        public string addressBookType { get; set; }
        public string addressBookCategory { get; set; }
        public string areaType { get; set; }
        public double latitude { get; set; }
        public double longitude { get; set; }
        public string code { get; set; }
        public bool enabled { get; set; }
    }
}
