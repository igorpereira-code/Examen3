using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscuelaNatacion.Core.CustomEntities.Queries
{
    [SwaggerSchema("Historial de Pagos por Estudiante: Muestra una consulta segun datos especificos")]

    public class HistorialPagoPorEstudiante
    {
        /// <summary>
        /// Id del Estudiante
        /// </summary>
        [SwaggerSchema(" Id del Estudiante")]
        public int IdEstudiante { get; set; }

        /// <summary>
        /// Nombre del Estudiante
        /// </summary>
        [SwaggerSchema("Nombre del Estudiante")]
        public string Estudiante { get; set; } = null!;

        /// <summary>
        /// Mes en el que realizo el pago
        /// </summary>
        [SwaggerSchema("Mes en el que realizo el pago")]
        public string Mes { get; set; } = null!;

        /// <summary>
        /// Monto pagado en el mes especificado
        /// </summary>
        [SwaggerSchema("Monto pagado en el mes especificado")]
        public decimal MontoPagado { get; set; }

        /// <summary>
        /// Metodo de pago
        /// </summary>
        [SwaggerSchema("Metodo de pago")]
        public string? MetodoPago { get; set; }

       
    }
}
