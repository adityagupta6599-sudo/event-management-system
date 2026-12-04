using EventManagement.Application.DTOs;
using FluentValidation;
namespace EventManagement.Application.Services;
public sealed class CreateEventRequestValidator : AbstractValidator<CreateEventRequest>
{
    public CreateEventRequestValidator() { RuleFor(x => x.Title).NotEmpty().MaximumLength(200); RuleFor(x => x.Description).MaximumLength(4000); RuleFor(x => x.Venue).NotEmpty().MaximumLength(300); RuleFor(x => x.Capacity).GreaterThan(0); RuleFor(x => x.EndDateTime).GreaterThan(x => x.StartDateTime); RuleFor(x => x.Category).IsInEnum(); }
}
public sealed class UpdateEventRequestValidator : AbstractValidator<UpdateEventRequest>
{
    public UpdateEventRequestValidator() { RuleFor(x => x.Title).NotEmpty().MaximumLength(200); RuleFor(x => x.Description).MaximumLength(4000); RuleFor(x => x.Venue).NotEmpty().MaximumLength(300); RuleFor(x => x.Capacity).GreaterThan(0); RuleFor(x => x.EndDateTime).GreaterThan(x => x.StartDateTime); RuleFor(x => x.Category).IsInEnum(); }
}
public sealed class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator() { RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256); RuleFor(x => x.Password).NotEmpty().MinimumLength(10); RuleFor(x => x.DisplayName).NotEmpty().MaximumLength(120); }
}
public sealed class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator() { RuleFor(x => x.Email).NotEmpty().EmailAddress(); RuleFor(x => x.Password).NotEmpty(); }
}
public sealed class ResetPasswordRequestValidator : AbstractValidator<ResetPasswordRequest>
{
    public ResetPasswordRequestValidator() { RuleFor(x => x.Token).NotEmpty(); RuleFor(x => x.NewPassword).NotEmpty().MinimumLength(10); }
}
public sealed class ProfileRequestValidator : AbstractValidator<ProfileRequest>
{
    public ProfileRequestValidator() { RuleFor(x => x.DisplayName).NotEmpty().MaximumLength(120); RuleFor(x => x.PhoneNumber).MaximumLength(30); }
}
public sealed class ChangeRoleRequestValidator : AbstractValidator<ChangeRoleRequest>
{
    public ChangeRoleRequestValidator() { RuleFor(x => x.Role).Must(x => x is "SuperAdmin" or "EventOrganiser" or "Participant").WithMessage("Unknown role."); }
}
