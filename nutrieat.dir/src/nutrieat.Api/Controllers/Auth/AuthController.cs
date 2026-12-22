using System.Reflection.Metadata.Ecma335;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using nutrieat.dir.src.nutrieat.Application.Auth.Dtos;
using nutrieat.dir.src.nutrieat.Application.Auth.Exceptions;
using nutrieat.dir.src.nutrieat.Application.Auth.Service;

namespace nutrieat.dir.src.nutrieat.Api.Controllers.Auth
{
    [AllowAnonymous]
    [ApiController]
    [Route("api/[controller]")]
    public sealed class AuthController(AuthRegisterService service, AuthLoginService loginService) : ControllerBase
    {
        private readonly AuthRegisterService _service = service;
        private AuthLoginService _loginService = loginService;

        [HttpPost("register")]
        public async Task<ActionResult> RegisterUser([FromBody] AuthRegisterDto body, CancellationToken ct)
        {
            try
            {
                var result = await _service.Register(body, ct);
                return StatusCode(StatusCodes.Status201Created, new { accessToken = result });
            }


            catch (EmailAlreadyExistException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (ExceptionGeneric ex)
            {
                return BadRequest(new { error = ex.Err });
            }
            catch (Exception ex)
            {

                return BadRequest(new { error = ex.Message });
            }

        }
        [HttpPost("login")]
        public async Task<ActionResult> LoginUser([FromBody] AuthLoginDto login, CancellationToken ct)
        {
            try
            {
                var result = await _loginService.Login(login, ct);
                return Ok(new { accessToken = result });
            }
            catch (EmailIsNullException ex)
            {
                return BadRequest(new {error = ex.Message});
            }
            catch (PasswordIsNullException ex)
            {
                return BadRequest(new {error = ex.Message});
            }
            catch (EmailNotExistException ex)
            {
                return BadRequest(new {error = ex.Message});
            }
            catch (IncorrectPasswordException ex)
            {
                return StatusCode(StatusCodes.Status401Unauthorized, new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new {error = ex.Message});
            }
        }

    }
}