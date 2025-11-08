using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscuelaNatacion.Core.CustomEntities.Queries
{
    [SwaggerSchema("Resumen del Estudiante: Muestra una consulta segun datos especificos")]

    public class ResumenEstudiante
    {
        /// <summary>
        /// Id del estudiante
        /// </summary>
        [SwaggerSchema("Id del estudiante")]
        public int IdEstudiante { get; set; }

        /// <summary>
        /// Nombre del Estudiante
        /// </summary>
        [SwaggerSchema("Nombre del Estudiante")]
        public string Estudiante { get; set; } = null!;

        /// <summary>
        /// Curso al que pertenecen los Estudiantes
        /// </summary>
        [SwaggerSchema("Curso al que pertenecen los Estudiantes")]
        public string Curso { get; set; } = null!;

        /// <summary>
        /// Total de Notificaciones enviadas
        /// </summary>
        [SwaggerSchema("Total de Notificaciones enviadas")]
        public int TotalNotificaciones { get; set; }

        /// <summary>
        /// Total de Pagos realizados
        /// </summary>
        [SwaggerSchema("Total de Pagos realizados")]
        public int TotalPagos { get; set; }
    }
}
