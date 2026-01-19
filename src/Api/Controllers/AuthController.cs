using Microsoft.AspNetCore.Mvc;

namespace JwtApi.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(
        [FromBody] LoginRequestDto request)
    {
        try
        {
            Console.WriteLine("Received login request for email: " + request.Email);
            Console.WriteLine("Password length: " + request.Password.Length);

            var token = await _authService.LoginAsync(
                request.Email,
                request.Password
            );

            Console.WriteLine("Generated token: " + token);

            return Ok(new AuthResponseDto(token));
        }
        catch
        {
            // Do NOT leak auth details
            return Unauthorized("Invalid credentials");
        }
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register(
    [FromBody] RegisterRequestDto request)
    {
        Console.WriteLine("Received registration request for email: " + request.Email);
        try
        {
            var token = await _authService.RegisterAsync(
                request.Email,
                request.Password
            );

            return Ok(new AuthResponseDto(token));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

}
