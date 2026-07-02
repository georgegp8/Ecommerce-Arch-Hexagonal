using FluentValidation;
using MixAndMatch.Application.UseCases.Auth.Commands;

namespace MixAndMatch.Application.UseCases.Auth.Validations;

public class ChangePasswordCommandValidator : AbstractValidator<ChangePasswordCommand>
{
    public ChangePasswordCommandValidator()
    {
        RuleFor(x => x.Codigo)
            .NotEmpty().WithMessage("El código OTP es obligatorio.")
            .Length(6).WithMessage("El código OTP debe tener 6 dígitos.");

        RuleFor(x => x.ContraseniaNueva)
            .NotEmpty().WithMessage("La contraseña nueva es obligatoria.")
            .MinimumLength(8).WithMessage("La contraseña nueva debe tener al menos 8 caracteres.");
    }
}
