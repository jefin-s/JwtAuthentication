using Microsoft.IdentityModel.Tokens;
using JwtAuthentication.Services.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace JwtAuthentication.Services
{
    public class JwtTokenServices : IJWTtokenService
    {
        private readonly IConfiguration _config;

        public JwtTokenServices(IConfiguration config)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));

            // Validate configuration to prevent null reference errors
            if (string.IsNullOrEmpty(_config["Jwt:Key"]))
                throw new InvalidOperationException("JWT Key is missing in configuration.");

            if (string.IsNullOrEmpty(_config["Jwt:Issuer"]))
                throw new InvalidOperationException("JWT Issuer is missing in configuration.");

            if (string.IsNullOrEmpty(_config["Jwt:Audience"]))
                throw new InvalidOperationException("JWT Audience is missing in configuration.");
        }

        public string GenerateToken(string username)
        {
            if (string.IsNullOrEmpty(username))
                throw new ArgumentException("Username cannot be null or empty.", nameof(username));

            // Retrieve the JWT key and ensure it's not null
            var jwtKey = _config["Jwt:Key"];
            if (jwtKey is null)
                throw new InvalidOperationException("JWT Key is missing in configuration.");

            // Create symmetric security key
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));

            // Create signing credentials
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // Add claims (for now only username)
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username)
            };

            // Create token
            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: creds
            );

            // Return token as string
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
