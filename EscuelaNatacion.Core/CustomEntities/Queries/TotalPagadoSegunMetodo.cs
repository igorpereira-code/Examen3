using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscuelaNatacion.Core.CustomEntities.Queries
{
    [SwaggerSchema("Total pagado segun el metodo: Muestra una consulta segun datos especificos")]

    public class TotalPagadoSegunMetodo
    {
        /// <summary>
        /// Metodo de pago
        /// </summary>
        [SwaggerSchema("Metodo de pago")]
        public string MetodoPago { get; set; }

        /// <summary>
        /// Total de Pagos realizados segun el metodo
        /// </summary>
        [SwaggerSchema("Total de Pagos realizados segun el metodo")]
        public decimal TotalPorMetodoDePago { get; set; }

        /// <summary>
        /// Numero de pagos realizados
        /// </summary>
        [SwaggerSchema("Numero de pagos realizados")]
        public int NumeroDePagos { get; set; }
    }
}
