using EscuelaNatacion.Infrastructure.DTOs;
using FluentValidation;
using System.Globalization;

namespace EscuelaNatacion.Infrastructure.Validators
{
    public class EstudianteDtoValidator : AbstractValidator<EstudianteDto>
    {
        public EstudianteDtoValidator()
        {
            RuleFor(x => x.Nombres)
                .NotEmpty().WithMessage("El nombre es obligatorio")
                .MaximumLength(50).WithMessage("El nombre no puede exceder los 50 caracteres");

            RuleFor(x => x.Apellidos)
                .NotEmpty().WithMessage("El apellido es obligatorio")
                .MaximumLength(50).WithMessage("El apellido no puede exceder los 50 caracteres");

            RuleFor(x => x.Direccion)
                .MaximumLength(100).WithMessage("La dirección no puede exceder los 100 caracteres");

            RuleFor(x => x.Correo)
                .EmailAddress().WithMessage("Debe ingresar un correo electrónico válido")
                .When(x => !string.IsNullOrEmpty(x.Correo));

            RuleFor(x => x.Genero)
                .NotEmpty().WithMessage("El género es obligatorio")
                .Must(g => g == "M" || g == "F")
                .WithMessage("El género debe ser 'M' o 'F'");

            RuleFor(x => x.FechaNacimiento)
                .Must(BeValidDateFormat)
                .WithMessage("La fecha de nacimiento debe tener el formato yyyy-MM-dd y ser válida");

            RuleFor(x => x.FechaRegistro)
                .Must(BeValidDateFormat)
                .WithMessage("La fecha de registro debe tener el formato yyyy-MM-dd y ser válida");

            RuleFor(x => x.IdCurso)
                .NotEmpty().WithMessage("Debes indicar el id del curso al que el estudiante pertenece");
        }

        private bool BeValidDateFormat(DateOnly? fecha)
        {
            if (fecha == null) return false;
            var fechaString = fecha.Value.ToString("yyyy-MM-dd");
            return DateOnly.TryParseExact(
                fechaString,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out _
            );
        }
    }
}

