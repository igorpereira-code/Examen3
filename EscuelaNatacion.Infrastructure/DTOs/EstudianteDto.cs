
namespace EscuelaNatacion.Infrastructure.DTOs
{
    public class EstudianteDto
    {
        public int IdEstudiante { get; set; }

        public string Nombres { get; set; } = null!;

        public string Apellidos { get; set; } = null!;

        public DateOnly? FechaNacimiento { get; set; }

        public string? Genero { get; set; }

        public string? Direccion { get; set; }

        public string? Telefono { get; set; }

        public string? Correo { get; set; }

        public DateOnly? FechaRegistro { get; set; }

        public bool? Estado { get; set; }

        public int IdCurso { get; set; }
    }
}
