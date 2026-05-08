using ERP.Application.DTOs;
using MediatR;
using System.Collections.Generic;

public class CreateDrsChallanCommand : IRequest<CreateDrsChallanResponse>
{
    public string UserBranch { get; set; } 
    public string UserCode { get; set; }   

    // Main Form Fields
    public string ManifestDateString { get; set; } 
    public string VehicleNo { get; set; }          
    public string VehicleType { get; set; }        
    public string FleetNo { get; set; }            
    public string Location { get; set; }           
    public string OpeningKm { get; set; }          
    public string Kilometer { get; set; }          
    public string Remarks { get; set; }            

    // GridView Data Summary
    public int TotalPcs { get; set; }              
    public decimal TotalWeight { get; set; }       

    // Docket Items from GridView
    public List<DocketItem> DocketItems { get; set; } = new List<DocketItem>();

    // Assumed property to hold the 'p_service' of the first docket for validation
    public string FirstDocketPService { get; set; }
}