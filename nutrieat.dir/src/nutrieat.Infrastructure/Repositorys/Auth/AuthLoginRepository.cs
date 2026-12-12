using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using nutrieat.dir.src.nutrieat.Application.Auth.Dtos;
using nutrieat.dir.src.nutrieat.Application.Auth.Interface;

namespace nutrieat.dir.src.nutrieat.Infrastructure.Repositorys.Auth
{
    public class AuthLoginRepository() : IAuthLogin
    {
        public Task<bool> EmailExist(string email, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task<string> Login(AuthLoginDto login, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task<bool> MatchPassword(string password, CancellationToken ct)
        {
            throw new NotImplementedException();
        }
    }
}