namespace PL.Controllers;

using BLL.DTO;
using BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using PL.Models;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    // POST: api/user/register
    [HttpPost("register")]
    public IActionResult Register([FromQuery] RegisterRequest request)
    {
        var userDto = new UserDTO
        {
            Username = request.Username,
            Email = request.Email,
            Password = request.Password,
            // Id is set by DB
        };

        _userService.Register(userDto);
        return StatusCode(StatusCodes.Status201Created, new { message = "Registration successful" });
    }

    // POST: api/user/login
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        var user = _userService.Login(request.Email, request.Password);

        if (user == null)
            return Unauthorized(new { message = "Invalid credentials" });

        return Ok(user);
    }

    // GET: api/user/{id}
    [HttpGet("{id}")]
    public IActionResult GetUserProfile(int id)
    {
        var user = _userService.GetUserById(id);
        return Ok(user);
    }

    // GET: api/user/search?query=John
    [HttpGet("search")]
    public IActionResult Search([FromQuery] string query)
    {
        var users = _userService.SearchUsers(query);
        return Ok(users);
    }

    // PATCH: api/user/5
    [HttpPatch("{id}")]
    public IActionResult UpdateUsername([FromRoute] int id, [FromBody] UpdateUsernameRequest request)
    {
        // We take the ID from the URL ({id}) and the new value from the Body
        _userService.UpdateUsername(id, request.NewUsername);

        return Ok(new { message = "Username updated successfully." });
    }
}