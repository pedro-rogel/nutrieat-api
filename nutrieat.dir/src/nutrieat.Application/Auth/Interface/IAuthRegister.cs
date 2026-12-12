using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using nutrieat.dir.src.nutrieat.Application.Auth.Dtos;

namespace nutrieat.dir.src.nutrieat.Application.Auth.Interface
{
    public interface IAuthRegister
    {
        Task<string> Register(AuthRegisterDto register, CancellationToken ct);
        Task<bool> EmailAlreadyExistAsync(string email, CancellationToken ct);
    }
}