using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserManagement.data;
using UserManagement.dto;
using UserManagement.exception;
using UserManagement.service;

namespace UserManagement.controller;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IPasswordHasher _hasher;
    private readonly IJwtTokenService _jwt;

    public AuthController(AppDbContext db, IPasswordHasher hasher, IJwtTokenService jwt)
    {
        _db = db;
        _hasher = hasher;
        _jwt = jwt;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> login([FromBody] LoginRequest req)
    {
        var user = await _db.users
    .Include(u => u.role)
    .FirstOrDefaultAsync(u => u.username == req.username);

        if (user == null) return Unauthorized("Bad credentials");
        if (!user.active) return Unauthorized("User is inactive");
        if (!_hasher.Verify(req.password, user.password)) return Unauthorized("Bad credentials");


        var token = _jwt.generateToken(user);
        return Ok(new LoginResponse(token));
    }
}
