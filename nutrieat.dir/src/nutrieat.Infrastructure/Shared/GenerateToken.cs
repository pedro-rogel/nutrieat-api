using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using nutrieat.API.src.models;
using nutrieat.dir.src.nutrieat.Application.Auth.Exceptions;

namespace nutrieat.dir.src.nutrieat.Infrastructure.Shared
{
    public class GenerateToken(SignInManager<IdentityUser> signInManager, IOptions<JwtSettings> jwtSettings, UserManager<IdentityUser> userManager)
    {
        private readonly SignInManager<IdentityUser> _signInManager = signInManager;
        private readonly JwtSettings _jwtSettings = jwtSettings.Value;
        private readonly UserManager<IdentityUser> _userManager = userManager;
        public async Task<string> GenerateTokenJwt(string email)
        {
            if (email is null)
            {
                throw new ExceptionGeneric(new Dictionary<string, string[]>
                {
                    ["error"] = ["Email is null"]
                });
            }
            var user = await _userManager.FindByEmailAsync(email) ?? throw new ExceptionGeneric(new Dictionary<string, string[]>
            {
                ["error"] = ["Email is null"]
            });

            var roles = await _userManager.GetRolesAsync(user);
            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, user.UserName!){}

            };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var tokenHandler = new JwtSecurityTokenHandler();
            if (_jwtSettings.Secret is null)
            {
                throw new ExceptionGeneric(new Dictionary<string, string[]>
                {
                    ["error"] = ["the secret_key is null or not found key"]
                });

            }
            var key = Encoding.ASCII.GetBytes(_jwtSettings.Secret);
            var token = tokenHandler.CreateToken(new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Issuer = _jwtSettings.Issuer,
                Audience = _jwtSettings.Audience,
                Expires = DateTime.UtcNow.AddHours(_jwtSettings.ExpirationHours),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            });
            var encodedToken = tokenHandler.WriteToken(token);
            return encodedToken;
        }
    }
}