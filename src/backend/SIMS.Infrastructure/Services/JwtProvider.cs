using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using SIMS.Domain.Entities;

namespace SIMS.Infrastructure.Services
{
    public interface IJwtProvider
    {
        string GenerateToken(User user);
    }

    public class JwtProvider : IJwtProvider
    {
        private readonly IConfiguration _configuration;

        public JwtProvider(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GenerateToken(User user)
        {
            var secretKey = _configuration["JwtSettings:SecretKey"] ?? "SIMS_Super_Secret_Secure_Security_Key_2026_Long_String";
            var issuer = _configuration["JwtSettings:Issuer"] ?? "SIMSApi";
            var audience = _configuration["JwtSettings:Audience"] ?? "SIMSClient";
            var expireMinutes = double.Parse(_configuration["JwtSettings:ExpireMinutes"] ?? "1440");

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.UserID.ToString()),
                new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
                new Claim(ClaimTypes.Role, user.Role)
            };

            if (user.StudentID.HasValue)
            {
                claims.Add(new Claim("StudentID", user.StudentID.Value.ToString()));
            }

            if (user.LecturerID.HasValue)
            {
                claims.Add(new Claim("LecturerID", user.LecturerID.Value.ToString()));
            }

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expireMinutes),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
