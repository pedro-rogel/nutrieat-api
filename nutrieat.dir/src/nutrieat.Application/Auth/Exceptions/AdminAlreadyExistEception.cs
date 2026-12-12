using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace nutrieat.dir.src.nutrieat.Application.Auth.Exceptions
{
    public sealed class EmailAlreadyExistException(string email):Exception($"Já existe o email {email} no sistema.")
    {
        
    }
}