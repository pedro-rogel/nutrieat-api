using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace nutrieat.dir.src.nutrieat.Application.Admin.Excepetions
{
    public sealed class AdminAlreadyExistException(string adminEmail):Exception($"Administrador {adminEmail} já existente para essa ccantina")
    {
        
    }
}