using EscuelaNatacion.Core.Entities;
using Swashbuckle.AspNetCore.Annotations;

namespace EscuelaNatacion.Infrastructure.Data;

[SwaggerSchema("Entidad Curso: Brinda informacion sobre los cursos existentes en la escuela")]
public partial class Curso : BaseEntity 
{
    //public int IdCurso { get; set; }

    /// <summary>
    /// Nombre del curso
    /// </summary>
    [SwaggerSchema("Nombre del curso")]

    public string Nombre { get; set; } = null!;

    /// <summary>
    /// Descripcion del curso
    /// </summary>
    [SwaggerSchema("Descripcion del curso")]

    public string? Descripcion { get; set; }

    /// <summary>
    /// Horario en el que funciona el curso
    /// </summary>
    [SwaggerSchema("Horario en el que funciona el curso")]

    public string? Horario { get; set; }

    /// <summary>
    /// Couta mensual que se debe pagar segun el curso
    /// </summary>
    [SwaggerSchema("Cuota mensual del curso")]

    public decimal CuotaMensual { get; set; }

    /// <summary>
    /// Estado del curso, si este esta activo o no
    /// </summary>
    [SwaggerSchema("Estado del curso")]

    public bool Estado { get; set; }

    
    public virtual ICollection<Estudiante> Estudiantes { get; set; } = new List<Estudiante>();
}
