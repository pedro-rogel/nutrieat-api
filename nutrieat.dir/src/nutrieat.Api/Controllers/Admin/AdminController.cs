using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using nutrieat.dir.src.nutrieat.Application.Admin.Dtos;
using nutrieat.dir.src.nutrieat.Application.Admin.Service;

namespace nutrieat.dir.src.nutrieat.Api.Admin.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public sealed class AdminController(AdminService service) : ControllerBase
    {
        private readonly AdminService _service = service;

        [HttpPost]
        public async Task<ActionResult<AdminResultDto>> RegisterAdminAsync([FromBody] AdminRequestDto body, CancellationToken ct)
        {
            var result = await _service.RegisterAdminAsync(body, ct);
            return StatusCode(StatusCodes.Status201Created, result);
        }
    }
}