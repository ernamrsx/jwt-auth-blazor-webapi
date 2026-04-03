using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserAuthApi.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace UserAuthApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private static List<User> users = new List<User>();

        [HttpPost("register")]
        public IActionResult Register(User user)
        {
            if (string.IsNullOrWhiteSpace(user.Username) ||
                string.IsNullOrWhiteSpace(user.Password))
            {
                return BadRequest("Username dan Password wajib diisi");
            }

            if (users.Any(u => u.Username == user.Username))
            {
                return BadRequest("Username sudah terdaftar");
            }

            user.Id = users.Count + 1;
            users.Add(user);

            return Ok("Register berhasil");
        }

        [HttpGet("check-username/{username}")]
        public IActionResult CheckUsername(string username)
        {
            var exists = users.Any(u => u.Username == username);
            return Ok(exists);
        }

        [HttpPost("login")]
        public IActionResult Login(User user)
        {
            if (string.IsNullOrWhiteSpace(user.Username) ||
                string.IsNullOrWhiteSpace(user.Password))
            {
                return BadRequest("Username dan Password wajib diisi");
            }

            var data = users.FirstOrDefault(u =>
                u.Username == user.Username &&
                u.Password == user.Password);

            if (data == null)
                return Unauthorized("Login gagal");

            var claims = new[]
            {
        new Claim(ClaimTypes.Name, data.Username)
    };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes("INI_SECRET_KEY_SUPER_PANJANG_12345"));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: creds);

            var jwt = new JwtSecurityTokenHandler().WriteToken(token);

            return Ok(jwt);
        }
    }
}
