namespace ERP.Application.DTOs;

// Profile DTOs
public class ProfileRequest
{
    public string UserCode { get; set; } = string.Empty;
}

public class ProfileResponse
{
    public string EMPLID { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string EmailID { get; set; } = string.Empty;
    public string MOBILE_NO { get; set; } = string.Empty;
}

public class UpdateProfileRequest
{
    public string UserCode { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Mobile { get; set; } = string.Empty;
}

// Menu DTOs
public class MenuSearchRequest
{
    public string Prefix { get; set; } = string.Empty;
}

public class MenuSearchResponse
{
    public string Text { get; set; } = string.Empty;
    public string FormUrl { get; set; } = string.Empty;
}

// Common response wrapper
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
}