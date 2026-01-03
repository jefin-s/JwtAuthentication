using JwtAuthentication.DTOs;
using JwtAuthentication.Models;
using JwtAuthentication.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private static List<User> Users = new();
    private readonly IJWTtokenService _jwtService;

    public AuthController(IJWTtokenService jwtService)
    {
        _jwtService = jwtService;
    }

    [HttpPost("register")]
    public IActionResult Register(RegisterDTOs dto)
    {
        if (Users.Any(u => u.Username == dto.Username))
            return BadRequest("User already exists");

        Users.Add(new User
        {
            Id = Users.Count + 1,
            Username = dto.Username,
            Password = dto.Password // Hash in real apps!
        });

        return Ok("User registered successfully");
    }

    [HttpPost("login")]
    public IActionResult Login(LoginDto dto)
    {
        var user = Users.SingleOrDefault(u => u.Username == dto.Username && u.Password == dto.Password);
        if (user == null) return Unauthorized("Invalid credentials");

        var token = _jwtService.GenerateToken(user.Username);
        return Ok(new { Token = token });
    }
}
