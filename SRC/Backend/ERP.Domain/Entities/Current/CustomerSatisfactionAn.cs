using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CustomerSatisfactionAn
{
    public int Id { get; set; }

    public int? CustomerCode { get; set; }

    public string? CustomerName { get; set; }

    public string? VendorName { get; set; }

    public string? MailId { get; set; }

    public string? Location { get; set; }

    public DateTime? Period { get; set; }

    public int? Q1 { get; set; }

    public int? Q2 { get; set; }

    public int? Q3 { get; set; }

    public int? Q4 { get; set; }

    public int? Q5 { get; set; }

    public int? Q6 { get; set; }

    public int? Q7 { get; set; }

    public int? Q8 { get; set; }

    public int? Q9 { get; set; }

    public string? Q10 { get; set; }

    public DateTime? EntryDate { get; set; }
}
