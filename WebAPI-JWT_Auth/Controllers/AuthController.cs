using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WebAPI_JWT_Auth.DTO;
using WebAPI_JWT_Auth.Models;

namespace WebAPI_JWT_Auth.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly DbContextJWT _context;
        private readonly IConfiguration _configuration;

        public AuthController(DbContextJWT context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // Register User and password -> hash
        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterDTO model)
        {
            var isUserExist = await _context.Users.FirstOrDefaultAsync(u => u.Username == model.UserName);
            if (isUserExist != null)
            {
                return BadRequest("Username already exists");
            }
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(model.Password);
            var user = new User
            {
                Username = model.UserName,
                PasswordHash = hashedPassword,
                Role = model.Role ?? "User"
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return Ok();
        }

        // Login
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDTO log)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == log.UserName);

            if (user == null || !BCrypt.Net.BCrypt.Verify(log.Password, user.PasswordHash))
            {
                return Unauthorized("Invalid username or password");
            }

            var token = GenerateJwtToken(user);
            return Ok(new { Token = token });
        }

        private string GenerateJwtToken(User user)

        {
            var jwtSettings = _configuration.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role ?? "User")
            };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
 

    }
}
