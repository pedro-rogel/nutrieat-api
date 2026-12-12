using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace nutrieat.dir.src.nutrieat.Application.Auth.Exceptions
{
    public sealed class ExceptionGeneric(IDictionary<string, string[]> fields) : Exception
    {
        public IDictionary<string, string[]> Err { get; } = fields;
    }
}