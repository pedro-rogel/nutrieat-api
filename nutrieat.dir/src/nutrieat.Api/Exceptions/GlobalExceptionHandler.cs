using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Diagnostics;
using nutrieat.dir.src.nutrieat.Application.Admin.Excepetions;

namespace nutrieat.dir.src.nutrieat.Api.Exceptions
{
    public sealed class GlobalExceptionHandler(IProblemDetailsService problem): IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellation)
        {
            if (exception is not AdminAlreadyExistException) return false;

            context.Response.StatusCode = StatusCodes.Status409Conflict;
            await problem.WriteAsync(new ProblemDetailsContext
            {
                HttpContext = context,
                ProblemDetails = new ProblemDetails
                {
                    Status = 409,
                    Title = exception.Message
                }
            });
            return true;
        }
    }
}