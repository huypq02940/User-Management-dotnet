namespace UserManagement.dto;

public class UserUpdateRequest
{
    public string? username { get; set; }
    public bool? active { get; set; }
    public long? roleId { get; set; }
}
