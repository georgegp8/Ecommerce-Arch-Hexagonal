using FluentValidation;
using MixAndMatch.Application.UseCases.PrendaImagen.Commands;

namespace MixAndMatch.Application.UseCases.PrendaImagen.Validations;

public class UploadPrendaImagenCommandValidator : AbstractValidator<UploadPrendaImagenCommand>
{
    public UploadPrendaImagenCommandValidator()
    {
        RuleFor(x => x.Archivo)
            .NotNull().WithMessage("El archivo es requerido.");
    }
}
