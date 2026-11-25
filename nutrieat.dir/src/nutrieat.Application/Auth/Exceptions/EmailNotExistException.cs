using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace nutrieat.dir.src.nutrieat.Application.Auth.Exceptions
{
    public class EmailNotExistException(string email):Exception($"O Email ${email} não está registrado. Entre em contato com algum administrador.")
    {
        
    }

}