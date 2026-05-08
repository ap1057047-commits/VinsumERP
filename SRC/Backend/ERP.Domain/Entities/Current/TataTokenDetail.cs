using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TataTokenDetail
{
    public int Id { get; set; }

    public string? AccessToken { get; set; }

    public DateTime? TokenDateTime { get; set; }

    public int? ExpiresIn { get; set; }

    public int? RefreshExpiresIn { get; set; }

    public string? RefreshToken { get; set; }

    public string? TokenType { get; set; }

    public string? NotBeforePolicy { get; set; }

    public string? SessionState { get; set; }

    public string? Scope { get; set; }
}
