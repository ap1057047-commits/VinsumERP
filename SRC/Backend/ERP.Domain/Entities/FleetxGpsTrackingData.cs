using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Domain.Entities
{
    public class FleetGpsTrackingData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Srno { get; set; }

        public DateTime? Dt { get; set; }

        public int? AccountId { get; set; }

        public int? VehicleId { get; set; }

        [StringLength(15)]
        public string? VehicleNo { get; set; }

        [StringLength(200)]
        public string? VehicleName { get; set; }

        [StringLength(100)]
        public string? VehicleMake { get; set; }

        [StringLength(200)]
        public string? VehicleModel { get; set; }

        [StringLength(100)]
        public string? DriverName { get; set; }

        public int? VehicleYear { get; set; }

        public int? GroupId { get; set; }

        public int? DriverId { get; set; }

        [StringLength(100)]
        public string? FuelType { get; set; }

        [Column(TypeName = "decimal(5, 2)")]
        public decimal? Speed { get; set; }

        [Column(TypeName = "decimal(9, 2)")]
        public decimal? TotalFuelConsumption { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal? TotalOdMeter { get; set; }

        [StringLength(200)]
        public string? Status { get; set; }

        [Column(TypeName = "decimal(10, 8)")]
        public decimal? Latitude { get; set; }

        [Column(TypeName = "decimal(11, 8)")]
        public decimal? Longitude { get; set; }

        public DateTime? LastUpdateAt { get; set; }

        public DateTime? LastStatusTime { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        public decimal? Mileage { get; set; }

        public DateTime? LastAccOn { get; set; }

        [Column(TypeName = "decimal(4, 2)")]
        public decimal? EngineOnDuration { get; set; }

        [StringLength(200)]
        public string? CurrentStatus { get; set; }

        [StringLength(500)]
        public string? Address { get; set; }

        [StringLength(50)]
        public string? VehicleType { get; set; }
    }
}