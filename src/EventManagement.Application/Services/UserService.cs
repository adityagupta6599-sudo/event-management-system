using EventManagement.Application.Abstractions;
using EventManagement.Application.DTOs;
namespace EventManagement.Application.Services;
public sealed class UserService(IUserRepository users) : IUserService
{
    public Task<IReadOnlyList<UserDto>> ListAsync(CancellationToken ct = default) => users.ListAsync(ct);
    public Task<UserDto> GetAsync(string id, CancellationToken ct = default) => users.GetAsync(id, ct);
    public async Task ChangeRoleAsync(string id, string role, CancellationToken ct = default)
    {
        if (role is not ("SuperAdmin" or "EventOrganiser" or "Participant")) throw new EventManagement.Domain.Exceptions.DomainException("Unknown role.");
        await users.ChangeRoleAsync(id, role, ct);
    }
    public Task SetActiveAsync(string id, bool active, CancellationToken ct = default) => users.SetActiveAsync(id, active, ct);
}
