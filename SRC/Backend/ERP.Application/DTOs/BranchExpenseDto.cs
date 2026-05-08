namespace ERP.Application.DTOs
{
    public class BranchExpenseDownloadResponse
    {
        public byte[] FileContent { get; set; }
        public string FileName { get; set; }
    }
}
