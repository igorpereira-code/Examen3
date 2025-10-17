
namespace EscuelaNatacion.Infrastructure.DTOs;

public class CursoDto
{
    public int IdCurso { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string? Horario { get; set; }

    public decimal CuotaMensual { get; set; }

    public bool Estado { get; set; }

}
