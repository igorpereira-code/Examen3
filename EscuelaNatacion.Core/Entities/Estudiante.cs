
using EscuelaNatacion.Core.Entities;
using Swashbuckle.AspNetCore.Annotations;

namespace EscuelaNatacion.Infrastructure.Data;

[SwaggerSchema("Entidad Estudiante: Datos de cada estudiante para su identificacion")]
public partial class Estudiante : BaseEntity
{
    //public int IdEstudiante { get; set; }

    /// <summary>
    /// Nombre(s) del estudiante
    /// </summary>
    [SwaggerSchema("Nombre(s) del estudiante")]
    public string Nombres { get; set; } = null!;

    /// <summary>
    /// Apellido(s) del estudiante
    /// </summary>
    [SwaggerSchema("Apellido(s) del estudiante")]
    public string Apellidos { get; set; } = null!;

    /// <summary>
    /// Fecha de nacimiento del estudiante
    /// </summary>
    [SwaggerSchema("Fecha de nacimiento del estudiante")]
    public DateOnly? FechaNacimiento { get; set; }

    /// <summary>
    /// Genero del Estudiante
    /// </summary>
    [SwaggerSchema("Genero del Estudiante")]
    public string? Genero { get; set; }

    /// <summary>
    /// Direccion del Estudiante
    /// </summary>
    [SwaggerSchema("Direccion del Estudiante")]
    public string? Direccion { get; set; }

    /// <summary>
    /// Telefono de referencia
    /// </summary>
    [SwaggerSchema("Telefono de referencia")]
    public string? Telefono { get; set; }

    /// <summary>
    /// Correo Electronico
    /// </summary>
    [SwaggerSchema("Correo Electronico")]
    public string? Correo { get; set; }

    /// <summary>
    /// Fecha de registro del Estudiante
    /// </summary>
    [SwaggerSchema("Fecha de registro del Estudiante")]
    public DateOnly? FechaRegistro { get; set; }

    /// <summary>
    /// Estado del estudiante
    /// </summary>
    [SwaggerSchema("Estado del estudiante")]
    public bool? Estado { get; set; }

    /// <summary>
    /// Id del curso al que pertenece
    /// </summary>
    [SwaggerSchema("Id del curso al que pertenece")]
    public int IdCurso { get; set; }

    public virtual Curso IdCursoNavigation { get; set; } = null!;

    public virtual ICollection<Notificacion> Notificacions { get; set; } = new List<Notificacion>();

    public virtual ICollection<Pago> Pagos { get; set; } = new List<Pago>();
}
