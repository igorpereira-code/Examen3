

using Swashbuckle.AspNetCore.Annotations;

namespace EscuelaNatacion.Infrastructure.DTOs
{
    
    [SwaggerSchema("Entidad Notificacion: Notificaciones neviadas a un estudiante especifico")]
    public class NotificacionDto
    {
        /// <summary>
        /// Id de Notificacion
        /// </summary>
        [SwaggerSchema("Id de Notificacion")]
        public int Id { get; set; }

        /// <summary>
        /// Id del Estudiante al que se le envia notificacion
        /// </summary>
        [SwaggerSchema("Id del Estudiante al que se le envia notificacion")]
        public int IdEstudiante { get; set; }

        /// <summary>
        /// Titulo de Notificacion
        /// </summary>
        [SwaggerSchema("Titulo de Notificacion")]
        public string Titulo { get; set; } = null!;

        /// <summary>
        /// Descripcion del mensaje
        /// </summary>
        [SwaggerSchema("Descripcion del mensaje")]
        public string Mensaje { get; set; } = null!;

        /// <summary>
        /// Fecha de envio
        /// </summary>
        [SwaggerSchema("Fecha de envio")]
        public DateOnly? FechaEnvio { get; set; }

        /// <summary>
        /// Tipo de mensaje
        /// </summary>
        [SwaggerSchema("Tipo de mensaje")]
        public string? Tipo { get; set; }

        /// <summary>
        /// Estado del Mensaje
        /// </summary>
        [SwaggerSchema("Estado del Mensaje")]
        public bool? Estado { get; set; }

    }
}
