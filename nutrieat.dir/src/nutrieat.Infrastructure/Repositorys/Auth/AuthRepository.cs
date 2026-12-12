using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using nutrieat.API.src.ApiDbContext;
using nutrieat.API.src.models;
using nutrieat.dir.src.nutrieat.Application.Auth.Dtos;
using nutrieat.dir.src.nutrieat.Application.Auth.Exceptions;
using nutrieat.dir.src.nutrieat.Application.Auth.Interface;
using nutrieat.dir.src.nutrieat.Infrastructure.Shared;

namespace nutrieat.dir.src.nutrieat.Infrastructure.Repository
{
    public class AuthRegisterRepository(ApiDbContext db, SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager, GenerateToken tokenGenerate) : IAuthRegister
    {
        private readonly ApiDbContext _db = db;
        private readonly SignInManager<IdentityUser> _signInManager = signInManager;
        private readonly UserManager<IdentityUser> _userManager = userManager;
        private readonly GenerateToken _tokengenerate = tokenGenerate;
        public async Task<string> Register(AuthRegisterDto register, CancellationToken ct)
        {
            var user = new IdentityUser
            {
                UserName = register.Email,
                Email = register.Email,
                EmailConfirmed = true
            };
            var result = await _userManager.CreateAsync(user, register.Password);
            if (!result.Succeeded)
            {
                var errors = result.Errors.GroupBy(err => err.Code).ToDictionary(group => group.Key, group => group.Select(err => err.Description).ToArray());
                throw new ExceptionGeneric(errors);
            }
            await _signInManager.SignInAsync(user, false);
            return await _tokengenerate.GenerateTokenJwt(user.Email);
        }


         public  Task<bool> EmailAlreadyExistAsync(string email, CancellationToken ct)
        {
            var normalizedEmail = email.ToLowerInvariant();

            return _db.Users.AsNoTracking().AnyAsync(val => val.Email!.ToLower() == normalizedEmail, ct);
        }
    }
}