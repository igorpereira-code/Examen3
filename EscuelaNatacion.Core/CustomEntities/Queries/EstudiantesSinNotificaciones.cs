using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscuelaNatacion.Core.CustomEntities.Queries
{
    [SwaggerSchema("Estudiantes sin Notificaciones: Muestra una consulta segun datos especificos")]

    public class EstudiantesSinNotificaciones
    {
        /// <summary>
        /// Id del Estudiante
        /// </summary>
        [SwaggerSchema("Id del Estudiante")]
        public int IdEstudiante { get; set; }

        /// <summary>
        /// Nombre del Estudiante
        /// </summary>
        [SwaggerSchema(" Nombre del Estudiante")]
        public string Estudiante { get; set; } = null!;

        /// <summary>
        /// Curso al que pertenece el Estudiante
        /// </summary>
        [SwaggerSchema("Curso al que pertenece el Estudiante")]
        public string Curso { get; set; } = null!;
    }
}
