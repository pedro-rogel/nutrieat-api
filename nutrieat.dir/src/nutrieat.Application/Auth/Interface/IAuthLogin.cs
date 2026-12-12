using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using nutrieat.dir.src.nutrieat.Application.Auth.Dtos;

namespace nutrieat.dir.src.nutrieat.Application.Auth.Interface
{
    public interface IAuthLogin
    {
        Task<string> Login(AuthLoginDto login, CancellationToken ct);

        Task <bool> EmailExist(string email, CancellationToken ct);

        Task <bool> MatchPassword(string password, CancellationToken ct);

    }
}