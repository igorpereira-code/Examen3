
using EscuelaNatacion.Core.Entities;
using Swashbuckle.AspNetCore.Annotations;

namespace EscuelaNatacion.Infrastructure.Data;

[SwaggerSchema("Entidad Pago: Registro de pagos realizados por estudiantes")]
public partial class Pago : BaseEntity
{
    //public int IdPago { get; set; }

    /// <summary>
    /// Id del Estudiante que realizo el pago
    /// </summary>
    [SwaggerSchema("Id del Estudiante que realizo el pago")]
    public int IdEstudiante { get; set; }

    /// <summary>
    /// Fecha en la que se realizo el pago
    /// </summary>
    [SwaggerSchema("Fecha en la que se realizo el pago")]
    public DateOnly? FechaPago { get; set; }

    /// <summary>
    /// Monto cancelado
    /// </summary>
    [SwaggerSchema("Monto cancelado")]
    public decimal Monto { get; set; }

    /// <summary>
    /// Mes al que correponde el pago 
    /// </summary>
    [SwaggerSchema("Mes al que correponde el pago ")]
    public string MesCorrespondiente { get; set; } = null!;

    /// <summary>
    /// Metodo de pago
    /// </summary>
    [SwaggerSchema("Metodo de pago")]
    public string? MetodoPago { get; set; }

    /// <summary>
    /// Estado del Pago
    /// </summary>
    [SwaggerSchema("Estado del Pago")]
    public string? Estado { get; set; }

    public virtual Estudiante IdEstudianteNavigation { get; set; } = null!;
}
