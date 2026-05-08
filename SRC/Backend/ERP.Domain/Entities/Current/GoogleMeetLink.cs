using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class GoogleMeetLink
{
    public DateOnly? MeetingDate { get; set; }

    public string? Link { get; set; }
}
