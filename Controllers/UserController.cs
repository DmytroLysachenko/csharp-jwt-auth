using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("/api/[controller]")]
public class UserController : ControllerBase
{
    private readonly TokenService _tokenService;
    private readonly IConfiguration _config;
    private static readonly List<User> _users = new List<User>
    {
        new User { Name = "Test", Password = "Password123" },
    };

    public UserController(TokenService tokenService, IConfiguration config)
    {
        _tokenService = tokenService;
        _config = config;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] User user)
    {
        var existingUser = _users.SingleOrDefault(u =>
            u.Name == user.Name && u.Password == user.Password
        );

        if (existingUser == null)
        {
            return Unauthorized("Invalid credentials ");
        }

        var token = _tokenService.GenerateToken(user.Name);

        return Ok(new { Token = token });
    }

    [HttpGet("secure-data")]
    [Authorize]
    public IActionResult GetSecureData()
    {
        return Ok(new { Data = "data" });
    }
}
