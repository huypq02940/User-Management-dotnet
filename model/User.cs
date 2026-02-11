namespace UserManagement.model;
public class User
{
    public long id{get;set;}
    public string username{get;set;} = default!;
    public string password{get;set;} = default!;
    public bool active{get;set;}
    public long roleId {get;set;}
    public Role role {get;set;} = default!;
}