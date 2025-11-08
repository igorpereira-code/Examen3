using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscuelaNatacion.Core.CustomEntities
{
    [SwaggerSchema("Cantidad de Estudaintes por Curso: Muestra una consulta segun datos especificos")]

    public class CantidadEstudiantePorCurso
    {

        /// <summary>
        /// Id del curso
        /// </summary>
    [SwaggerSchema("Id del curso")]
        public int IdCurso { get; set; }

        /// <summary>
        /// Nombre del curso
        /// </summary>
    [SwaggerSchema("Nombre del curso")]
        public string Curso { get; set; }

        /// <summary>
        /// Cantidad total de estudiantes
        /// </summary>
    [SwaggerSchema("Cantidad total de estudiantes")]
        public int TotalEstudiantes { get; set; }
    }
}
