using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscuelaNatacion.Core.CustomEntities.Queries
{
    [SwaggerSchema("Estudiantes con mas Notificaciones Enviadas: Muestra una consulta segun datos especificos")]

    public class EstudiantesConMasNotificacionesEnviadas
    {
        /// <summary>
        /// Id del Estudiante
        /// </summary>
        [SwaggerSchema("Id del Estudiante")]
        public int IdEstudiante { get; set; }

        /// <summary>
        /// Nombre del estudiante
        /// </summary>
        [SwaggerSchema("Nombre del estudiante")]
        public string Estudiante { get; set; }

        /// <summary>
        /// Total de notificaciones enviadas
        /// </summary>
        [SwaggerSchema("Total de notificaciones enviadas")]
        public int TotalNotificaciones { get; set; }
    }
}
