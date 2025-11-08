using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscuelaNatacion.Core.CustomEntities.Queries
{
    [SwaggerSchema("Estudiantes Activos por Genero: Muestra una consulta segun datos especificos")]

    public class EstudiantesActivosPorGenero
    {

        /// <summary>
        /// Genero del estudiante
        /// </summary>
        [SwaggerSchema("Genero del estudiante")]
        public string Genero { get; set; }

        /// <summary>
        /// Total de Estudiantes
        /// </summary>
        [SwaggerSchema("Total de Estudiantes")]
        public int Total { get; set; }
    }
}
