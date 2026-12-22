using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Identity;
using nutrieat.dir.src.nutrieat.Application.Auth.Dtos;
using nutrieat.dir.src.nutrieat.Application.Auth.Exceptions;
using nutrieat.dir.src.nutrieat.Application.Auth.Interface;
using nutrieat.dir.src.nutrieat.Infrastructure.Persistence;
using nutrieat.dir.src.nutrieat.Infrastructure.Shared;

namespace nutrieat.dir.src.nutrieat.Infrastructure.Repositorys.Auth
{

    public class AuthLoginRepository(ApiDbContext db, UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager, GenerateToken token) : IAuthLogin
    {
        private readonly ApiDbContext _db = db;
        private readonly UserManager<IdentityUser> _userManager = userManager;
        private readonly SignInManager<IdentityUser> _signManager = signInManager;
        private readonly GenerateToken _token = token;
        public async Task<bool> EmailNotExist(string email, CancellationToken ct)
        {
            var userMail = await _userManager.FindByEmailAsync(email);

            return userMail is not null;
        }

        public async Task<string> Login(AuthLoginDto login, CancellationToken ct)
        {
            var result = await _signManager.PasswordSignInAsync(login.Email!, login.Password!, false, true);

            if (result.IsLockedOut)
            {
                throw new ExceptionGeneric(new Dictionary<string, string[]>
                {
                    ["Error"] = ["Conta temporariamente bloqueada."]
                });
            }

            if (result.IsNotAllowed)
            {
                throw new ExceptionGeneric(new Dictionary<string, string[]>
                {
                    ["Error"] = ["O login não está permitido para esta conta."]
                });
            }
            if (!result.Succeeded) throw new IncorrectPasswordException();
            return await _token.GenerateTokenJwt(login.Email!);
        }


    }
}