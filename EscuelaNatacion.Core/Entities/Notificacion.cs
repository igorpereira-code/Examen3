namespace EscuelaNatacion.Infrastructure.Data;

public partial class Notificacion
{
    public int IdNotificacion { get; set; }

    public int IdEstudiante { get; set; }

    public string Titulo { get; set; } = null!;

    public string Mensaje { get; set; } = null!;

    public DateOnly? FechaEnvio { get; set; }

    public string? Tipo { get; set; }

    public bool? Estado { get; set; }

    public virtual Estudiante IdEstudianteNavigation { get; set; } = null!;
}
