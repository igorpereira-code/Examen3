using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscuelaNatacion.Core.QueryFilters
{
    [SwaggerSchema("Filtracion de Estudiantes bajo parametros especificos")]
    public class EstudianteQueryFilter : PaginationQueryFilter
    {
        /// <summary>
        /// Id de Estudiante
        /// </summary>
        [SwaggerSchema("Id del Estudiante")]
        public int? Id { get; set; }

        /// <summary>
        /// Nombre(s) de estudiante
        /// </summary>
        [SwaggerSchema("Nombre(s)")]
        public string? Nombre { get; set; }

        /// <summary>
        /// Genero del Estudiante
        /// </summary>
        [SwaggerSchema("Genero del estudiante")]
        public string? Genero { get; set; }

        /// <summary>
        /// Telefono del Estudiante
        /// </summary>
        [SwaggerSchema("Telefono del estudiante")]
        public string? Telefono { get; set; }

        /// <summary>
        /// Email del Estudiante
        /// </summary>
        [SwaggerSchema("Email del Estudiante")]
        public string? Correo { get; set; }

    }
}
