using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace nutrieat.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class HealthController : ControllerBase
    {
        private readonly IHostEnvironment _environment;
        public HealthController(IHostEnvironment environment)
        {
            _environment = environment;
        }

        [HttpGet]
        [ProducesResponseType(typeof(TypedResults), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [AllowAnonymous]
        public Ok<object> GetHealth()
        {
            return TypedResults.Ok<object>(new
            {
                status = "UP",
                Environment = _environment.EnvironmentName,
                Message = "Status ok"
            });
        }
    }
}