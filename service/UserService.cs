using Microsoft.EntityFrameworkCore;
using UserManagement.data;
using UserManagement.dto;
using UserManagement.exception;
using UserManagement.model;

namespace UserManagement.service;

public interface IUserService
{
    Task<List<UserResponse>> getAllUsers();
    Task<UserResponse> getUserById(long id);
    Task<UserResponse> addUser(UserRequest req);
    Task<UserResponse> updateUser(UserUpdateRequest req, long id);
    Task deleteUser(long id);
    Task<UserResponse> getByUsername(string username);
}

public class UserService : IUserService
{
    private readonly AppDbContext _db;
    private readonly IPasswordHasher _hasher;

    public UserService(AppDbContext db, IPasswordHasher hasher)
    {
        _db = db;
        _hasher = hasher;
    }

    public async Task<List<UserResponse>> getAllUsers()
    {
        var users = await _db.users.Include(u => u.role).ToListAsync();
        return users.Select(mapToResponse).ToList();
    }

    public async Task<UserResponse> getUserById(long id)
    {
        var user = await _db.users.Include(u => u.role).FirstOrDefaultAsync(u => u.id == id);
        if (user == null) throw new CustomResourceNotFoundException("Khong tim thay user voi id: " + id);
        return mapToResponse(user);
    }

    public async Task<UserResponse> addUser(UserRequest req)
    {
        if (await _db.users.AnyAsync(u => u.username == req.username))
            throw new Exception("Ten " + req.username + " da ton tai");

        var role = await _db.roles.FirstOrDefaultAsync(r => r.id == req.roleId!.Value);
        if (role == null)
            throw new CustomResourceNotFoundException("Vai tro " + req.roleId + "khong tim thay");

        var user = new User
        {
            username = req.username!,
            password = _hasher.Hash(req.password!),
            active = req.active!.Value,
            roleId = role.id
        };

        _db.users.Add(user);
        await _db.SaveChangesAsync();

        user.role = role;
        return mapToResponse(user);
    }

    public async Task<UserResponse> updateUser(UserUpdateRequest req, long id)
    {
        var user = await _db.users.Include(u => u.role).FirstOrDefaultAsync(u => u.id == id);
        if (user == null) throw new CustomResourceNotFoundException("Khong tim thay user voi id: " + id);

        if (req.username != null) user.username = req.username;
        if (req.active != null) user.active = req.active.Value;

        if (req.roleId != null)
        {
            var role = await _db.roles.FirstOrDefaultAsync(r => r.id == req.roleId.Value);
            if (role == null)
                throw new CustomResourceNotFoundException("Vai tro " + req.roleId + "khong tim thay");

            user.roleId = role.id;
            user.role = role;
        }

        await _db.SaveChangesAsync();
        return mapToResponse(user);
    }

    public async Task deleteUser(long id)
    {
        var user = await _db.users.FirstOrDefaultAsync(u => u.id == id);
        if (user == null) throw new CustomResourceNotFoundException("Khong tim thay user voi id: " + id);

        _db.users.Remove(user);
        await _db.SaveChangesAsync();
    }

    public async Task<UserResponse> getByUsername(string username)
    {
        var user = await _db.users.Include(u => u.role).FirstOrDefaultAsync(u => u.username == username);
        if (user == null) throw new CustomResourceNotFoundException("Khong tim thay user");
        return mapToResponse(user);
    }

    private static UserResponse mapToResponse(User u) => new UserResponse
    {
        id = u.id,
        username = u.username,
        password = u.password,
        active = u.active,
        roleId = u.roleId,
        roleName = u.role?.name
    };
}