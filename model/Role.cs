namespace UserManagement.model;
public class Role
{
    public long id{get;set;}
    public string name{get;set;} = default!;
    public ICollection<User> users{get;set;} = new List<User>();
}