
public class PagoDto
{
    public int IdPago { get; set; }

    public int IdEstudiante { get; set; }


    public DateOnly? FechaPago { get; set; }

    public decimal Monto { get; set; }

    public string MesCorrespondiente { get; set; } = null!;

    public string? MetodoPago { get; set; }

    public string? Estado { get; set; }
}

