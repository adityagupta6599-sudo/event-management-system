using Microsoft.AspNetCore.Identity;
namespace EventManagement.Infrastructure.Persistence;
public sealed class ApplicationUser : IdentityUser { public bool IsActive { get; set; } = true; public string? DisplayName { get; set; } }
