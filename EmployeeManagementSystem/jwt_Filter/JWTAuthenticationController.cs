using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EmployeeManagementSystem.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace EmployeeManagementSystem.jwt_Filter
{
    [Route("api/[controller]")]
    [ApiController]
    public class JWTAuthenticationController : ControllerBase
    {

        private readonly JwtModel _jwt;
        private readonly EmployeeDbContext _context;

        public JWTAuthenticationController(JwtModel jwtSettings, EmployeeDbContext context)
        {
            _jwt = jwtSettings;
            _context = context;
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var user = await _context.Employees
                    .FirstOrDefaultAsync(e => e.Email.ToLower() == model.Email.ToLower() && e.MobileNo == model.MobileNo);

                if (user == null)
                    return Unauthorized("Invalid email or password.");

                // Simple password check (Plain text - Not recommended for production)
                //var loginresonse = new Loginresponse();


                var claims = new[]
                  {
                new Claim(JwtRegisteredClaimNames.Sub, "testuser"),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                };

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var value = new JwtSecurityToken(
                    issuer: _jwt.Issuer,
                    audience: _jwt.Audience,
                    claims: claims,
                    expires: DateTime.Now.AddMinutes((double)_jwt.ExpiryTimeInMinutes),
                    signingCredentials: creds
                    );
                var JwtToken = "Bearer " + new JwtSecurityTokenHandler().WriteToken(value);


                //var token = new JwtSecurityTokenHandler().WriteToken(value);

                return Ok(new
                {
                    message = "Login successful",
                    UserId = user.EmpId,
                    Name = user.Name,
                    Email = user.Email,
                    MobileNo = user.MobileNo,
                    Role = user.role,
                    token = JwtToken

                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    
}
}
