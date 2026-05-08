using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TokenDetailAdaquareBkp11aug2025
{
    public int TokenId { get; set; }

    public string? AccessToken { get; set; }

    public DateTime? TokenDateTime { get; set; }

    public int? ExpiresIn { get; set; }

    public string? TokenType { get; set; }

    public string? Jti { get; set; }
}
