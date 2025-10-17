

namespace EscuelaNatacion.Infrastructure.DTOs
{
    public class NotificacionDto
    {
        public int IdNotificacion { get; set; }

        public int IdEstudiante { get; set; }

        public string Titulo { get; set; } = null!;

        public string Mensaje { get; set; } = null!;

        public DateOnly? FechaEnvio { get; set; }

        public string? Tipo { get; set; }

        public bool? Estado { get; set; }

    }
}
