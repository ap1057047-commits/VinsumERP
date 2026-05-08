using MediatR;

namespace ERP.Application.DTOs
{
  



    public class TcsDetailsForUpdateRequest : IRequest<TcsDetailsForUpdateResponse>
    {
        public int TCSNumber { get; set; }

        public string LoginBranch {  get; set; }    

    }

    public class TcsDetailsForUpdateResponse
    {
        public TCSDetails TcsData { get; set; }
        public VehicleVendorDetails VehicleData { get; set; }
    }


    public class TCSDetails

    {
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string TCSDate { get; set; }
        public string TcsType { get; set; }
        public string VehicleType { get; set; }
        public string Mode { get; set; }
        public string VehicleNo { get; set; }
        public string DriverName { get; set; }
        public string DriverNo { get; set; }
        public string? Ownername { get; set; }
        public string? Ownerno { get; set; }
        public int Vehiclecapacity { get; set; }
        public int Tcsweight { get; set; }
        public int TouchingPoint { get; set; }
        public string? Remark { get; set; }
        public string? Via1 { get; set; }
        public string? Via2 { get; set; }
        public string? Via3 { get; set; }
        public string? Via4 { get; set; }
        public string? Via5 { get; set; }
        public string? SealNo { get; set; }
        public int WeighbridgeWeight { get; set; }
        public string? PaymentType { get; set; }
        public string? UpdownTrip { get; set; }

    }

    public class VehicleVendorDetails
    {

        public string? VehicleOwnerName { get; set; }
        public string? VehicleOwnerMobileNumber { get; set; }
        public string? VendorPanNumber { get; set; }
        public string? VendorName { get; set; }
        public string? VehicleSize { get; set; }


    }





}
