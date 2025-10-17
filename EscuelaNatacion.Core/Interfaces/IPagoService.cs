using EscuelaNatacion.Infrastructure.Data;


namespace EscuelaNatacion.Core.Interfaces
{
    public interface IPagoService
    {
        Task<IEnumerable<Pago>> GetAllPagosAsync();

        Task<Pago> GetPago(int id);


        Task InsertPagoAsync(Pago pago);

        Task UpdatePagoAsync(Pago pago);

        Task<IEnumerable<Pago>> GetPagoByIdEstudianteAsync(int id);



    }
}
