using Swashbuckle.AspNetCore.Annotations;
using System.Net;
using System.Text.Json.Serialization;

namespace EscuelaNatacion.Core.CustomEntities
{
    [SwaggerSchema("Entidad Response Data: Muestra mensajes cuando las distintas solicitudes son enviadas")]

    public class ResponseData
    {
        /// <summary>
        /// Datos de la Paginacion
        /// </summary>
    [SwaggerSchema("Datos de la Paginacion")]
       
        public PagedList<object> Pagination { get; set; }

        /// <summary>
        /// Mensaje de la exception
        /// </summary>
    [SwaggerSchema("Mensaje de la exception")]
        public Message[] Messages { get; set; }
        [JsonIgnore]

        /// <summary>
        /// Estado Http de respuesta
        /// </summary>
    [SwaggerSchema("Estado Http de respuesta")]
        public HttpStatusCode StatusCode { get; set; }
    }
}
