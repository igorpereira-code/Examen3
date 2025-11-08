using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscuelaNatacion.Core.QueryFilters
{
    /// <summary>
    /// Filtra los parametros de Curso
    /// </summary>
    [SwaggerSchema("Filtra los parametros de Curso")]

    public class CursoQueryFilter : PaginationQueryFilter
    {
        /// <summary>
        /// Id de Curso
        /// </summary>
        [SwaggerSchema("Id del Curso")]
        public int? Id { get; set; }

        /// <summary>
        /// Horario en el que funciona el curso
        /// </summary>
        [SwaggerSchema("Horario en el que funciona el curso")]
        public string? Horario { get; set; }

    }
}
