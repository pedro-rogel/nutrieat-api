using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace nutrieat.dir.src.nutrieat.Application.Auth.Exceptions
{
    public sealed class EmailIsNullException(string field):Exception($"O Campo {field} não pode ser nulo ")
    {
        
    }
    public sealed class PasswordIsNullException(string field):Exception($"O Campo {field} não pode ser nulo ")
    {
        
    }
}