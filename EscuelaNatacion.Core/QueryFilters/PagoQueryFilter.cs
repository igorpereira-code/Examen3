using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscuelaNatacion.Core.QueryFilters
{
    /// <summary>
    /// Filtra los parametros de Pago
    /// </summary>
    [SwaggerSchema("Filtracion de Pagos bajo parametros especificos")]
    public class PagoQueryFilter : PaginationQueryFilter
    {
        /// <summary>
        /// Id del Pago
        /// </summary>
        [SwaggerSchema("Id del Pago")]
        public int? Id { get; set; }

        /// <summary>
        /// Id del Estudiante
        /// </summary>
        [SwaggerSchema("Id del Estudiante")]
        public int? IdEstudiante { get; set; }

        /// <summary>
        /// Mes Correspondiente del pago
        /// </summary>
        [SwaggerSchema("Mes Correspondiente de apago")]
        public string? MesCorrespondiente { get; set; }

        /// <summary>
        /// Metodo de pago
        /// </summary>
        [SwaggerSchema("Metodo de pago")]
        public string? MetodoPago { get; set; }
    }
}
