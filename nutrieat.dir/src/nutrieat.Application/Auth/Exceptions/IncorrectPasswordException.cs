using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace nutrieat.dir.src.nutrieat.Application.Auth.Dtos
{
    public sealed class IncorrectPasswordException():Exception("Senha não corresponde com a senha registrada. Entre em contato com o administrador.")
    {
        
    }
}