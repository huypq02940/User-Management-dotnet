namespace UserManagement.dto;

public class LoginResponse
{
    public string token { get; set; } = default!;
    public LoginResponse(string token) => this.token = token;
}
