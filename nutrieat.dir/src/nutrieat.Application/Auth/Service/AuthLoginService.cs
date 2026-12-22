using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using nutrieat.dir.src.nutrieat.Application.Auth.Dtos;
using nutrieat.dir.src.nutrieat.Application.Auth.Exceptions;
using nutrieat.dir.src.nutrieat.Application.Auth.Interface;

namespace nutrieat.dir.src.nutrieat.Application.Auth.Service
{
    public class AuthLoginService(IAuthLogin repositoryLogin)
    {
        private readonly IAuthLogin _repositoryLogin = repositoryLogin;
        public async Task<string> Login(AuthLoginDto login, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(login.Email)) throw new EmailIsNullException(nameof(login.Email));
            if (string.IsNullOrWhiteSpace(login.Password)) throw new PasswordIsNullException(nameof(login.Password));
            var email = login.Email.Trim();
            if (!await _repositoryLogin.EmailNotExist(email, ct)) throw new EmailNotExistException(email);


            var token = await _repositoryLogin.Login(login with {Email = email}, ct);

            return token;


        }
    }
}