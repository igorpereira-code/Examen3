using EscuelaNatacion.Infrastructure.DTOs;
using FluentValidation;
using System.Globalization;


namespace EscuelaNatacion.Infrastructure.Validators
{
    public class NotificacionDtoValidator : AbstractValidator<NotificacionDto>
    {
        public NotificacionDtoValidator()
        {
            RuleFor(x => x.IdEstudiante)
                .NotNull().NotEmpty().WithMessage("El id del estudiante es requerido");
            RuleFor(x => x.Titulo)
                .NotNull().NotEmpty().WithMessage("El titulo del mensaje es requerido").MaximumLength(50)
                .WithMessage("La longitud del titulo debe ser menor a 50 caracteres");
            RuleFor(x => x.FechaEnvio)
           .Must(BeValidDateFormat)
           .WithMessage("La fecha de la notificacion debe tener el formato yyyy-MM-dd y ser una fecha válida");
        }
        private bool BeValidDateFormat(DateOnly? fecha)
        {
            if (fecha == null)
                return false;

            // Convertir a string y validar el formato exacto
            var fechaString = fecha.Value.ToString("yyyy-MM-dd");
            return DateOnly.TryParseExact(fechaString, "yyyy-MM-dd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out _);
        }
    }

}
