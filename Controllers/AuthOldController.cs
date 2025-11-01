using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
public class AuthOldController : Controller
{
    [HttpPost("login")]
    public IActionResult Login([FromBody] UserLogin model)
    {
        Console.WriteLine($"Login attempt for user: {model.Username}");

        if (model.Username == "test" && model.Password == "password")
        {
            var token = TokenService.GenerateToken(model.Username);
            Console.WriteLine("Login successful, token generated.");
            return Ok(new { token });
        }

        Console.WriteLine("Unauthorized attempt for user: " + model.Username);
        return Unauthorized();
    }
}

public class UserLogin
{
    public string Username { get; set; }
    public string Password { get; set; }
}
