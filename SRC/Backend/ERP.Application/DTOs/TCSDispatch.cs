using DocumentFormat.OpenXml.Presentation;
using System.ComponentModel.DataAnnotations;

namespace ERP.Application.DTOs
{
    public class ShowTCSDetailRequest
    {
        [Required(ErrorMessage = "Login Branch not found")]
        public string LoginBranch { get; set; }


        [Required(ErrorMessage = "Validation: Please Enter TCS No")]
        public int TCSNumber { get; set; }


        [Required(ErrorMessage = "Validation: Please Select Dispatched By!")]
        public string DispatchMode { get; set; }


        [Required(ErrorMessage = "Validation: Please fill Courier Name!")]
        public string CourierName { get; set; }


        [Required(ErrorMessage = "Validation: Please Fill Dispatch No.!")]
        public string CourierNumber { get; set; }


        [Required(ErrorMessage = "Validation: Please Select Dispatch Date !")]
        public DateTime DispatchDate { get; set; }


        [Required(ErrorMessage = "Validation: Please Select Dispatch To Branch !")]
        public string DispatchToBranch { get; set; }



    }

    public class ShowTCSDetailResponse
    {


        public int TCSNumber { get; set; }
        public string TCSDate { get; set; }
        public string VendorName { get; set; }
        public string? VehicleNumber { get; set; }
        public string? TCSOrigin { get; set; }
        public string? TCSDestination { get; set; }
        public decimal? LorryHire { get; set; }

    }



}
