using System.ComponentModel.DataAnnotations;

namespace ERP.Application.DTOs
{
    public class WaterBillExpenseDataDto
    {
        public int Id { get; set; }
        public string Branch { get; set; }
        public string Zone { get; set; }
        public string PropertyType { get; set; }
        public string BillNo { get; set; }
        public string VendorName { get; set; }
        public DateTime BillDate { get; set; }
        public DateTime BillingMonth { get; set; }
        public DateTime ReceivingDate { get; set; }
        public string Description { get; set; }
        public int StaffQty { get; set; }
        public int LabourQty { get; set; }
        public int AllQty { get; set; }
        public decimal AvrgLtr { get; set; }
        public decimal AvrgLtrPerMonth { get; set; }
        public string ItemName { get; set; }
        public int ItemSize { get; set; }
        public decimal UsedQty { get; set; }
        public decimal TotalUsedLtr { get; set; }
        public decimal Rate { get; set; }
        public decimal LastMonthAmnt { get; set; }
        public decimal Amount { get; set; }
        public decimal PerLitreCost { get; set; }
        public long ExtraWaterUsed { get; set; }
        public DateTime CheckDate { get; set; }
        public string Remarks { get; set; }
        public DateTime? SubmissionInAccount { get; set; }
        public string UTRDetails { get; set; }
        public DateTime? PaymentDate { get; set; }
    }

    public class ZoneDto1
    {
        public string ZoneName { get; set; }
    }

    public class EmployeeCountDto
    {
        public int EmployeeCount { get; set; }
    }

    public class LastMonthAmountDto
    {
        public decimal Amount { get; set; }
    }

    public class WaterBillReportDto
    {
        public int Id { get; set; }
        public string Branch { get; set; }
        public string Zone { get; set; }
        public string Property_Type { get; set; }
        public string Bill_No { get; set; }
        public string Vendor_Name { get; set; }
        public DateTime Bill_Date { get; set; }
        public DateTime Billing_Month { get; set; }
        public DateTime Receiving_Date { get; set; }
        public string Description { get; set; }
        public int Staff_Qty { get; set; }
        public int Labour_Qty { get; set; }
        public int All_Qty { get; set; }
        public decimal Avrg_Ltr { get; set; }
        public decimal Avrg_Ltr_Per_Month { get; set; }
        public string Item_Name { get; set; }
        public int Item_Size { get; set; }
        public decimal Used_Qty { get; set; }
        public decimal Total_Used_Ltr { get; set; }
        public decimal Rate { get; set; }
        public decimal LastMonthAmnt { get; set; }
        public decimal Amount { get; set; }
        public decimal Per_litre_Cost { get; set; }
        public long Extra_Water_Used { get; set; }
        public DateTime Check_Date { get; set; }
        public string Remarks { get; set; }
        public DateTime? Submission_In_Account { get; set; }
        public string UTR_Details { get; set; }
        public DateTime? Payment_Date { get; set; }
    }

    public class SaveWaterBillDto
    {
        [Required(ErrorMessage = "Branch is required")]
        public string Branch { get; set; }

        [Required(ErrorMessage = "Zone is required")]
        public string Zone { get; set; }

        [Required(ErrorMessage = "Property Type is required")]
        public string PropertyType { get; set; }

        public string BillNo { get; set; }

        [Required(ErrorMessage = "Vendor Name is required")]
        public string VendorName { get; set; }

        [Required(ErrorMessage = "Bill Date is required")]
        public DateTime BillDate { get; set; }

        [Required(ErrorMessage = "Billing Month is required")]
        public DateTime BillingMonth { get; set; }

        [Required(ErrorMessage = "Receiving Date is required")]
        public DateTime ReceivingDate { get; set; }

        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Staff Quantity is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Staff Quantity must be greater than 0")]
        public int StaffQty { get; set; }

        [Required(ErrorMessage = "Labour Quantity is required")]
        [Range(0, int.MaxValue, ErrorMessage = "Labour Quantity must be 0 or greater")]
        public int LabourQty { get; set; }

        public int AllQty { get; set; }

        [Required(ErrorMessage = "Average Litre Per Person is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Average Litre must be greater than 0")]
        public decimal AvrgLtr { get; set; }

        public decimal AvrgLtrPerMonth { get; set; }

        [Required(ErrorMessage = "Item Name is required")]
        public string ItemName { get; set; }

        [Required(ErrorMessage = "Item Size is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Item Size must be greater than 0")]
        public int ItemSize { get; set; }

        [Required(ErrorMessage = "Used Quantity is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Used Quantity must be greater than 0")]
        public decimal UsedQty { get; set; }

        public decimal TotalUsedLtr { get; set; }

        [Required(ErrorMessage = "Rate is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Rate must be greater than 0")]
        public decimal Rate { get; set; }

        public decimal LastMonthAmnt { get; set; }
        public decimal Amount { get; set; }
        public decimal PerLitreCost { get; set; }
        public long ExtraWaterUsed { get; set; }

        [Required(ErrorMessage = "Check Date is required")]
        public DateTime CheckDate { get; set; }

        public string Remarks { get; set; }
        public DateTime? SubmissionInAccount { get; set; }
        public string UTRDetails { get; set; }
        public DateTime? PaymentDate { get; set; }
    }

    public class UpdateWaterBillDto
    {
        [Required(ErrorMessage = "ID is required")]
        public int Id { get; set; }

        public DateTime? PaymentDate { get; set; }

        public string UTRDetails { get; set; }
    }
}
