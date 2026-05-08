namespace ERP.Application.DTOs
{
    public class DiscussionPointItem
    {
        public string Id { get; set; }
        public string Date { get; set; }
        public string Department { get; set; }
        public string Sub_Dpt { get; set; }
        public string Point_of_Discussion { get; set; }
        public string Reference_Documents { get; set; }
        public string UOM { get; set; }
        public string Target { get; set; }
        public string Actual { get; set; }
        public string Remarks { get; set; }
        public string Dept_code { get; set; }
    }

    public class DiscussionPointUpdateItem
    {
        public string id { get; set; }
        public string target { get; set; }
        public string actual { get; set; }
        public string remarks { get; set; }
        public string updated_by { get; set; }
    }

    public class DiscussionPointUpdateResponse
    {
        public bool Success { get; set; }
    }
}
