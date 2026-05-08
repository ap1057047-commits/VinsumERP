using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CtGateInOut
{
    public int Gateid { get; set; }

    public string? Vehicleno { get; set; }

    public string? DriverName { get; set; }

    public string? DriverMobile { get; set; }

    public DateTime? Intime { get; set; }

    public DateTime? Outtime { get; set; }

    public string? InAudUser { get; set; }

    public DateTime? InAudDate { get; set; }

    public string? OutAudUser { get; set; }

    public DateTime? OutAudDate { get; set; }

    public string? Dwbno { get; set; }

    public string? VehicleSize { get; set; }

    public int? CustCode { get; set; }

    public int? Mnfhdrid { get; set; }

    public int? NoOfBoxes { get; set; }

    public int? NoOfInv { get; set; }
}
