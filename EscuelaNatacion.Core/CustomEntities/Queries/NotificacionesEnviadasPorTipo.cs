using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscuelaNatacion.Core.CustomEntities.Queries
{
    [SwaggerSchema("Notificaciones enviadas por Tipo: Muestra una consulta segun datos especificos")]

    public class NotificacionesEnviadasPorTipo
    {
        /// <summary>
        /// Tipo de notificacion
        /// </summary>
        [SwaggerSchema("Tipo de notificacion")]
        public string Tipo { get; set; }

        /// <summary>
        /// Total de notificcaciones
        /// </summary>
        [SwaggerSchema("Total de notificcaciones")]
        public int TotalNotificaciones { get; set; }
    }
}
