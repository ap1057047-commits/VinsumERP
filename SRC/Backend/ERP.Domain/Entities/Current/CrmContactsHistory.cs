using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CrmContactsHistory
{
    public long? Id { get; set; }

    public string Salutation { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string AccountName { get; set; } = null!;

    public string? Title { get; set; }

    public string? ReportsTo { get; set; }

    public string? Description { get; set; }

    public long? Phone { get; set; }

    public string Email { get; set; } = null!;

    public string? MailingStreet { get; set; }

    public string? MailingState { get; set; }

    public string? MailingCity { get; set; }

    public long? MailingPostalCode { get; set; }

    public string? MailingCountry { get; set; }

    public long? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public long? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
