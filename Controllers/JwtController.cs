using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


    [Route("Jwt")]
    public class JwtController : Controller
    {
        private readonly IConfiguration _config;
        private readonly AppDbContext _context;

        public JwtController(IConfiguration config, AppDbContext context)
        {
            _config = config;
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        // 📌 Registrasi pengguna baru
        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] LoginRequest request)
        {
            if (_context.Users.Any(u => u.Username == request.Username))
            {
                return BadRequest(new { message = "Username sudah digunakan" });
            }

            var user = new User
            {
                Username = request.Username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Registrasi berhasil!" });
        }

        // 📌 Login pengguna
        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == request.Username);

            if (user == null || !VerifyPassword(request.Password, user.PasswordHash))
            {
                Console.WriteLine("❌ Login gagal: Username atau password salah.");
                return Unauthorized(new { message = "Username atau password salah" });
            }

            var token = GenerateJwtToken(user.Username);

            Console.WriteLine("✅ Token berhasil dibuat: " + token); // 🔹 Debugging token

            return Ok(new { token });
        }

        // 📌 Fungsi untuk membuat JWT Token dengan klaim yang benar
        private string GenerateJwtToken(string username)
        {
            var jwtSettings = _config.GetSection("JwtSettings");
            var key = Encoding.UTF8.GetBytes(jwtSettings["Secret"]);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, username),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.NameIdentifier, username), // ✅ Tambahkan NameIdentifier
                new Claim(ClaimTypes.Name, username)
            };

            var token = new JwtSecurityToken(
                jwtSettings["Issuer"],
                jwtSettings["Audience"],
                claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256)
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        // 📌 Endpoint untuk mengakses Dashboard dengan autentikasi JWT
        [Authorize]
        [HttpGet("Dashboard")]
        public IActionResult Dashboard()
        {
            Console.WriteLine("🔹 Semua Klaim yang ditemukan:");
            foreach (var claim in User.Claims)
            {
                Console.WriteLine($"🔹 {claim.Type}: {claim.Value}");
            }

            var username = User.Identity?.Name;
            Console.WriteLine("Username dari token: " + username);

            if (string.IsNullOrEmpty(username))
            {
                return Unauthorized(new { message = "Token tidak valid atau tidak ditemukan." });
            }

            ViewData["Username"] = username;
            return View("Dashboard");
        }

        // 📌 Verifikasi password pengguna
        private bool VerifyPassword(string inputPassword, string storedHash)
        {
            return BCrypt.Net.BCrypt.Verify(inputPassword, storedHash);
        }
    }
