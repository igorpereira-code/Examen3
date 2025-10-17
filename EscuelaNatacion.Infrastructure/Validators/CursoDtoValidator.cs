using EscuelaNatacion.Infrastructure.DTOs;
using FluentValidation;

namespace EscuelaNatacion.Infrastructure.Validators
{
    public class CursoDtoValidator : AbstractValidator<CursoDto>
    {
        public CursoDtoValidator() 
        {
            RuleFor(x => x.IdCurso)
                .GreaterThan(0)
                .WithMessage("El Id del curso debe ser mayor que 0");
            RuleFor(x => x.CuotaMensual)
                .NotNull()
                .GreaterThan(0)
                .WithMessage("El valor de la cuota no puede ser 0 o estar vacio");
            RuleFor(x => x.Horario)
                .NotEmpty()
                .WithMessage("El horario no puede estar vacío")
                .MaximumLength(100).WithMessage("No puedes ingresar más de 50 caracteres en el horario");
            RuleFor(x => x.Nombre)
                .NotEmpty().WithMessage("El curso debe tener un título")
                .WithMessage("El horario no puede estar vacío")
                .MaximumLength(100).WithMessage("No puedes ingresar más de 50 caracteres en el Nombre del curso");


        }

    }
}
