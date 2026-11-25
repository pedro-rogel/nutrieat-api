using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace nutrieat.dir.src.nutrieat.Application.Admin.Excepetions
{
    public sealed class HasAnExistingCanteenException(string canteenName): Exception($"A cantina {canteenName} não existe na base de dados")
    {
        
    }
}