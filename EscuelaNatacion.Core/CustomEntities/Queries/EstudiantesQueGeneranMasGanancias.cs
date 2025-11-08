using EscuelaNatacion.Infrastructure.Data;
using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscuelaNatacion.Core.CustomEntities.Queries
{
    [SwaggerSchema("Estudaintes que Generan mas Ganancias: Muestra una consulta segun datos especificos")]

    public class EstudiantesQueGeneranMasGanancias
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
        /// Curso al que pertenece el estudiante
        /// </summary>
        [SwaggerSchema("Curso al que pertenece el estudiante")]
        public string Curso { get; set; } = null!;

        /// <summary>
        /// Total cancelado del Estudiante
        /// </summary>
        [SwaggerSchema("Total cancelado del Estudiante")]
        public decimal TotalPagado { get; set; }
    }
}
