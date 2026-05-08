using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Domain.Entities.Current;

[Table("LabourMaster")]
public partial class LabourMaster
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int LabourId { get; set; }

    [StringLength(50)]
    public string? LabourCode { get; set; }

    [StringLength(50)]
    public string? BusinessUnit { get; set; }

    [StringLength(50)]
    public string? BranchCode { get; set; }

    [StringLength(50)]
    public string? VendorCode { get; set; }

    [StringLength(100)]
    public string? FirstName { get; set; }

    [StringLength(100)]
    public string? LastName { get; set; }

    public DateOnly? Doj { get; set; }

    [StringLength(50)]
    public string? LabourType { get; set; }

    [StringLength(20)]
    public string? PanNo { get; set; }

    [StringLength(20)]
    public string? AadharNo { get; set; }

    public string? AadharDocPath { get; set; }

    [StringLength(20)]
    public string? Mobile { get; set; }

    public string? Address { get; set; }

    [StringLength(50)]
    public string? BiomaxCode { get; set; }

    [StringLength(20)]
    public string? ActiveStatus { get; set; }

    [StringLength(10)]
    public string? SelfPunch { get; set; }

    [StringLength(50)]
    public string? SupervisorId { get; set; }

    [StringLength(20)]
    public string? IfscCode { get; set; }

    [StringLength(100)]
    public string? BankName { get; set; }

    [StringLength(100)]
    public string? BankBranch { get; set; }

    [StringLength(50)]
    public string? AccountNumber { get; set; }

    public decimal? Amount { get; set; }

    [StringLength(50)]
    public string? GeneratedBy { get; set; }

    public DateTime? GeneratedDate { get; set; }

    [StringLength(50)]
    public string? LastUpdatedBy { get; set; }

    public DateTime? LastUpdatedDate { get; set; }
}
