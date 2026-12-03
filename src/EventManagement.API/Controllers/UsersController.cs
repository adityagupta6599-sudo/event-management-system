using EventManagement.Application.Abstractions;
using EventManagement.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace EventManagement.API.Controllers;
[ApiController, Asp.Versioning.ApiVersion(1.0), Authorize(Policy = "SuperAdmin"), Route("api/v{version:apiVersion}/users")]
public sealed class UsersController(IUserService users) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IReadOnlyList<UserDto>>> List(CancellationToken ct) => Ok(await users.ListAsync(ct));
    [HttpGet("{id}")] public async Task<ActionResult<UserDto>> Get(string id, CancellationToken ct) => Ok(await users.GetAsync(id, ct));
    [HttpPut("{id}/role")] public async Task<IActionResult> ChangeRole(string id, EventManagement.Application.DTOs.ChangeRoleRequest request, CancellationToken ct) { await users.ChangeRoleAsync(id, request.Role, ct); return NoContent(); }
    [HttpPut("{id}/active")] public async Task<IActionResult> SetActive(string id, EventManagement.Application.DTOs.SetActiveRequest request, CancellationToken ct) { await users.SetActiveAsync(id, request.IsActive, ct); return NoContent(); }
}
