using EmployeeManagement.Data;
using EmployeeManagement.Interface;
using EmployeeManagement.Models;
using EmployeeManagement.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EmployeeManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly ApplicationDbContext _context;
        private readonly IEmployeeRepository _employeeRepository;
        public AuthController(IConfiguration configuration,ApplicationDbContext context, IEmployeeRepository employeeRepository)
        {
            _configuration = configuration;
            _context = context;
            _employeeRepository = employeeRepository;
        }

        [HttpPost("Login")]
        public IActionResult Login(LoginRequest login)
        {
            var user = _employeeRepository.GetLoginDetails(login.Username, login.Password);
            //var user = _context.Logins.FirstOrDefault(x => x.Username == login.Username && x.Password == login.Password);

            if (user == null)
                return Unauthorized("Invalid Credentials");

            var token = GenerateToken(user.Username);

            return Ok(new
            {
                token = token,
                message = "Login Successful"
            });


            //if (login.Username!="admin"||login.Password!="admin123")
            //    return Unauthorized("Invalid Credentials");

            //var token = GenerateToken(login.Username);

            //return Ok(new
            //{
            //    token = token,
            //    message = "Login Successful"
            //});

        }

        [NonAction]
        public string GenerateToken(string username)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, "Admin")
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["JWT:Key"]!)
            );

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["JWT:Issuer"],
                audience: _configuration["JWT:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(Convert.ToDouble(_configuration["JWT:ExpiryMinutes"])),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
