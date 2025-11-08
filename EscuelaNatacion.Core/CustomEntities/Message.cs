using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscuelaNatacion.Core.CustomEntities
{
    [SwaggerSchema("Entidad Mansaje: Muestra mensajes segun la ejecucion del programa")]

    public class Message
    {
        /// <summary>
        /// Tipo de mensaje 
        /// </summary>
        [SwaggerSchema("Tipo de mensaje ")]
        public string Type { get; set; }

        /// <summary>
        /// Descripcion del mensaje segun el tipo
        /// </summary>
        [SwaggerSchema("Descripcion del mensaje segun el tipo")]
        public string Description { get; set; }
    }
}
