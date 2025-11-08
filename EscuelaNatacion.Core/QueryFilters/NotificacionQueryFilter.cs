using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscuelaNatacion.Core.QueryFilters
{

    /// <summary>
    /// Filtra los parametros de Notificacion
    /// </summary>
     [SwaggerSchema("Filtracion de Notificaciones bajo parametros especificos")]
    public class NotificacionQueryFilter : PaginationQueryFilter
    {
        /// <summary>
        /// Id de la Notificacion
        /// </summary>
        [SwaggerSchema("Id de la Notificacion")]
        public int? Id { get; set; }

        /// <summary>
        /// Id de Estudiante
        /// </summary>
        [SwaggerSchema("Id del Estudiante")]
        public int? IdEstudiante { get; set; }



        /// <summary>
        /// Tipo de notificacion
        /// </summary>
        [SwaggerSchema("Tipo de notificacion")]
        public string? Tipo { get; set; }


    }
}
