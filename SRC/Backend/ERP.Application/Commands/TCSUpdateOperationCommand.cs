using ERP.Application.DTOs;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace ERP.Application.Commands
{
    public class TCSUpdateOperationCommand : IRequest<CommonResponse>
    {
       
        public int TcsNo { get; set; }

        [Required(ErrorMessage = "Validation : Please Provide Branch!!")]
        public string ToBranch { get; set; }

        [Required(ErrorMessage = "Validation : Please Provide Vehicle Type!!")]
        public string VehicleType { get; set; }

        [Required(ErrorMessage = "Validation : Enter Provide Vehicle Number!!")]
        public string VehicleNumber { get; set; }

        [Required(ErrorMessage = "Validation : Please Provide Driver Name!!")]
        public string DriverName { get; set; }

        [Required(ErrorMessage = "Validation : Please Provide Driver No!!")]
        public string DriverNo { get; set; }

        [Required(ErrorMessage = "Validation : Please Provide Owner Name!!")]
        public string OwnerName { get; set; }

        [Required(ErrorMessage = "Validation : Please Provide Owner No!!")]
        public string OwnerNo { get; set; }
         
        public string VehicleSize  { get; set; }
         
        public string Remark { get; set; }
         
        public string UserCode { get; set; }

        [Required(ErrorMessage = "Validation : Please Provide TCS Type!!")]
        public string TcsType { get; set; } // "LC" or "TC"
         
        public int TouchingPoint { get; set; }
         
        public string UpdownStatus { get; set; }
         
        public string PaymentTypeInput { get; set; }
        public string? Via1 { get; set; }
        public string? Via2 { get; set; }
        public string? Via3 { get; set; }
        public string? Via4 { get; set; }
        public string? Via5 { get; set; }
    }
}
