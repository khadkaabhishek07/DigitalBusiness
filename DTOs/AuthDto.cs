namespace DigitalBusiness.DTOs;

public class RegisterDto
{
    public string FullName { get; set; } = string.Empty;
    
    public string CompanyName { get; set; } = string.Empty;
    
    public string Email { get; set; } = string.Empty;
    
    public string ContactNumber { get; set; } = string.Empty;
    
    public string Password { get; set; } = string.Empty;
    
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class LoginDto
{
    public string Email { get; set; } = string.Empty;
    
    public string Password { get; set; } = string.Empty;
}

public class AuthResponseDto
{
    public bool Success { get; set; }
    
    public string? Message { get; set; }
    
    public string? Token { get; set; }
    
    public UserDto? User { get; set; }
}

public class UserDto
{
    public string Id { get; set; } = string.Empty;
    
    public string FullName { get; set; } = string.Empty;
    
    public string Email { get; set; } = string.Empty;
    
    public string? CompanyName { get; set; }
    
    public string? ContactNumber { get; set; }
}
