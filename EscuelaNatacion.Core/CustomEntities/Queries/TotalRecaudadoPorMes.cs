using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscuelaNatacion.Core.CustomEntities.Queries
{
    [SwaggerSchema("Total recaudado por Mes: Muestra una consulta segun datos especificos")]

    public class TotalRecaudadoPorMes
    {
        /// <summary>
        /// Mes en el que se realizaron pagos
        /// </summary>
        [SwaggerSchema("Mes en el que se realizaron pagos")]
        public string Mes { get; set; }

        /// <summary>
        /// Total recaudado en el mes
        /// </summary>
        [SwaggerSchema("Total recaudado en el mes")]
        public decimal TotalRecaudado { get; set; }
    }
}
