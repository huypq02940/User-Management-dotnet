using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserManagement.dto;
using UserManagement.service;

namespace UserManagement.controller;

[ApiController]
[Route("api/users")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    [Authorize(Roles = "ADMIN")]
    public async Task<ActionResult<List<UserResponse>>> getAllUsers()
        => Ok(await _userService.getAllUsers());

    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<UserResponse>> getMyInfo()
    {
        var username = User?.Identity?.Name;
        if (string.IsNullOrWhiteSpace(username)) return Unauthorized();
        return Ok(await _userService.getByUsername(username));
    }

    [HttpGet("{id:long}")]
    [Authorize(Roles = "ADMIN")]
    public async Task<ActionResult<UserResponse>> getUserById(long id)
        => Ok(await _userService.getUserById(id));

    [HttpPost]
    [Authorize(Roles = "ADMIN")]
    public async Task<ActionResult<UserResponse>> addUser([FromBody] UserRequest req)
    {
        var created = await _userService.addUser(req);
        return StatusCode(201, created);
    }

    [HttpPut("{id:long}")]
    [Authorize(Roles = "ADMIN")]
    public async Task<ActionResult<UserResponse>> updateUser([FromBody] UserUpdateRequest req, long id)
        => Ok(await _userService.updateUser(req, id));

    [HttpDelete("{id:long}")]
    [Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> deleteUser(long id)
    {
        await _userService.deleteUser(id);
        return NoContent();
    }
}
