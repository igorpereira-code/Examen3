using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscuelaNatacion.Core.Entities
{
    [SwaggerSchema("Entidad Base para todas las tablas")]
    public class BaseEntity
    {
        /// <summary>
        /// Identificador de cada entidad
        /// </summary>
        [SwaggerSchema("Identificador de Entidades")]
        public int Id { get; set; }
    }
}
