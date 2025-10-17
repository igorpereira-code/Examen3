
using FluentValidation;
using System.Globalization;


namespace EscuelaNatacion.Infrastructure.Validators
{
    public class PagoDtoValidator : AbstractValidator<PagoDto>
    {

        public PagoDtoValidator()
        {
            RuleFor(x => x.Monto)
                .GreaterThan(0).WithMessage("El monto no puede ser 0")
                .NotNull().WithMessage("El monto del curso es un campo requerido");

            RuleFor(x => x.MesCorrespondiente)
            .NotNull().NotEmpty().WithMessage("Debes especificar de qué mes se está realizando el pago")
                 .Must(m => m != null && MesesValidos.Contains(m.ToUpperInvariant()))
                 .WithMessage("El mes correspondiente debe ser uno de los 12 meses del año");


            RuleFor(x => x.MetodoPago)
            .NotNull().NotEmpty().WithMessage("Debes especificar el método de pago")
            .Must(m => m != null && MetodosPagoValidos.Contains(m.ToUpperInvariant()))
             .WithMessage("El método de pago debe ser QR, EFECTIVO o TARJETA");


            RuleFor(x => x.IdEstudiante)
               .NotNull().NotEmpty().WithMessage("El id del estudiante es requerido");

           RuleFor(x => x.FechaPago)
          .Must(BeValidDateFormat)
          .WithMessage("La fecha de pago debe tener el formato yyyy-MM-dd y ser una fecha válida");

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
        private static readonly string[] MesesValidos = new[]
        {
            "ENERO", "FEBRERO", "MARZO", "ABRIL", "MAYO", "JUNIO",
            "JULIO", "AGOSTO", "SEPTIEMBRE", "OCTUBRE", "NOVIEMBRE", "DICIEMBRE"
        };

        private static readonly string[] MetodosPagoValidos = new[]
        {
            "QR", "EFECTIVO", "TARJETA"
        };

    }
}
