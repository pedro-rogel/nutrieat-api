using System.Reflection.Metadata.Ecma335;
using Microsoft.AspNetCore.Mvc;
using nutrieat.dir.src.nutrieat.Application.Auth.Dtos;
using nutrieat.dir.src.nutrieat.Application.Auth.Exceptions;
using nutrieat.dir.src.nutrieat.Application.Auth.Service;

namespace nutrieat.dir.src.nutrieat.Api.Controllers.Auth
{
    [ApiController]
    [Route("api/[controller]")]
    public sealed class AuthController(AuthService service) : ControllerBase
    {
        private readonly AuthService _service = service;

        [HttpPost("register")]
        public async Task<ActionResult> RegisterUser([FromBody] AuthRegisterDto body, CancellationToken ct)
        {
            try
            {
                var result = await _service.Register(body, ct);
                return StatusCode(StatusCodes.Status201Created, result);
            }

            catch (ExceptionGeneric)
            {
                return BadRequest();
            }
            catch (EmailAlreadyExistException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }

        }

    }
}