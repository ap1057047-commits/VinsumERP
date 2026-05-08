namespace ERP.Application.DTOs
{
    public class CustomerAdviseSearchRequestDto
    {
        public string Branch { get; set; } = string.Empty;
        public string Customer { get; set; } = string.Empty;
    }

    public class CustomerAdviseRemarksDto
    {
        public string Zone { get; set; } = string.Empty;
        public string BranchCode { get; set; } = string.Empty;
        public string CustomerCode { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public decimal? AdviceAmount { get; set; }
        public string OutstandingRemarks { get; set; } = string.Empty;
        public string CollectionRemarks { get; set; } = string.Empty;
        public string UnsubmittedRemarks { get; set; } = string.Empty;
    }

    public class SaveCustomerAdviseRemarksDto
    {
        public List<CustomerAdviseRemarksItemDto> Items { get; set; } = new();
    }

    public class CustomerAdviseRemarksItemDto
    {
        public bool IsSelected { get; set; }
        public string BranchCode { get; set; } = string.Empty;
        public string CustomerCode { get; set; } = string.Empty;
        public decimal? AdviceAmount { get; set; }
        public string OutstandingRemarks { get; set; } = string.Empty;
        public string CollectionRemarks { get; set; } = string.Empty;
        public string UnsubmittedRemarks { get; set; } = string.Empty;
    }

    public class DeleteCustomerAdviseRemarksDto
    {
        public List<DeleteCustomerAdviseRemarksItemDto> Items { get; set; } = new();
    }

    public class DeleteCustomerAdviseRemarksItemDto
    {
        public bool IsSelected { get; set; }
        public string BranchCode { get; set; } = string.Empty;
        public string CustomerCode { get; set; } = string.Empty;
    }

    public class CustomerAdviseRemarksReportDto
    {
        public string Zone { get; set; } = string.Empty;
        public string CustomerCode { get; set; } = string.Empty;
        public string CustBranch { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public decimal? AdviceAmount { get; set; }
        public string OutstandingRemarks { get; set; } = string.Empty;
        public string CollectionRemarks { get; set; } = string.Empty;
        public string UnsubmittedRemarks { get; set; } = string.Empty;
        public string EntryBy { get; set; } = string.Empty;
        public string EntryOn { get; set; } = string.Empty;
        public string ModifyBy { get; set; } = string.Empty;
        public string ModifyOn { get; set; } = string.Empty;
    }


    public class CustomerDto
    {
        public string Text { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
    }

    public class CommandResultDto
    {
        public bool Success { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
    }
}
