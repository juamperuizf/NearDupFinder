namespace Services.DTOs;

public class LoginResponseDto
{
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool Success { get; set; } = false;
    public string? ErrorMessage { get; set; } = null;
}