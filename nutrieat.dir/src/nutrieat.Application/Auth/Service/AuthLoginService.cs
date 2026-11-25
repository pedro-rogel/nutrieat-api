using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using nutrieat.dir.src.nutrieat.Application.Auth.Dtos;
using nutrieat.dir.src.nutrieat.Application.Auth.Exceptions;
using nutrieat.dir.src.nutrieat.Application.Auth.Interface;

namespace nutrieat.dir.src.nutrieat.Application.Auth.Service
{
    public class AuthLoginService(IAuthLogin repository, CancellationToken ct)
    {
        private readonly IAuthLogin _repository = repository;
        private readonly CancellationToken _ct = ct;

        public async Task<string> Login(AuthLoginDto login, CancellationToken ct)
        {
            if (login.Email is null) throw new EmailIsNullException(nameof(login.Email));
            if (login.Password is null) throw new PasswordIsNullException(nameof(login.Password));
            var email = login.Email.Trim();
            if (!await _repository.EmailExist(email, _ct)) throw new EmailNotExistException(email);
            if (!await _repository.MatchPassword(login.Password, _ct)) throw new IncorrectPasswordException();

            var token = await _repository.Login(login, _ct);

            return token;


        }
    }
}