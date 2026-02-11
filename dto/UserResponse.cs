namespace UserManagement.dto;

public class UserResponse
{
    public long id { get; set; }
    public string? username { get; set; }
    public string? password { get; set; }   
    public bool active { get; set; }
    public long roleId { get; set; }
    public string? roleName { get; set; }
}
