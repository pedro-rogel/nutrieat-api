using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Npgsql.EntityFrameworkCore.PostgreSQL.Storage.Internal.Mapping;
using nutrieat.dir.src.nutrieat.Application.Auth.Dtos;
using nutrieat.dir.src.nutrieat.Application.Auth.Exceptions;
using nutrieat.dir.src.nutrieat.Application.Auth.Interface;

namespace nutrieat.dir.src.nutrieat.Application.Auth.Service
{
    public class AuthRegisterService(IAuthRegister repositoryRegister)
    {

        private readonly IAuthRegister _repositoryRegister = repositoryRegister;



        public async Task<string> Register(AuthRegisterDto register, CancellationToken ct)
        {

            var fieldsNull = register.GetType().GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance).Where(field =>
            {
                var value = field.GetValue(register);
                return value is null || (value is string text && string.IsNullOrWhiteSpace(text));
            }).ToList();

            if (fieldsNull.Any())
            {
                throw new ExceptionGeneric(new Dictionary<string, string[]>
                {
                    ["Error"] = fieldsNull.Select(field => $"The {field.Name} field is null or empty")
                   .ToArray()
                });
            }

            if (await _repositoryRegister.EmailAlreadyExistAsync(register.Email, ct)) throw new EmailAlreadyExistException(register.Email);


            var token = await _repositoryRegister.Register(register, ct);

            return token;
        }
    }
}