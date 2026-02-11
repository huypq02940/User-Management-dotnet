using System.ComponentModel.DataAnnotations;

namespace UserManagement.dto;

public class UserRequest
{
    [Required(ErrorMessage = "Không để trống username")]
    [RegularExpression(@".*\S.*", ErrorMessage = "Không để trống username")]
    public string? username { get; set; }

    [Required(ErrorMessage = "Không để trống password")]
    [RegularExpression(@".*\S.*", ErrorMessage = "Không để trống password")]
    public string? password { get; set; }

    [Required(ErrorMessage = "Không được để trống active")]
    public bool? active { get; set; }

    [Required(ErrorMessage = "Không để trống roleId")]
    public long? roleId { get; set; }
}
