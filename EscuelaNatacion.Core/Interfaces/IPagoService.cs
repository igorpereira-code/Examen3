using EscuelaNatacion.Core.CustomEntities;
using EscuelaNatacion.Core.CustomEntities.Queries;
using EscuelaNatacion.Core.QueryFilters;
using EscuelaNatacion.Infrastructure.Data;


namespace EscuelaNatacion.Core.Interfaces
{
    public interface IPagoService
    {
        Task<ResponseData> GetAllPagosAsync(PagoQueryFilter pagoQueryFilter);

        Task<Pago> GetPago(int id);


        Task InsertPagoAsync(Pago pago);

        Task UpdatePagoAsync(Pago pago);

        Task<IEnumerable<Pago>> GetPagoByIdEstudianteAsync(int id);

        //Queries
        Task<IEnumerable<TotalPagadoSegunMetodo>> GetTotalPagadoSegunMetodoAsync();
        Task<IEnumerable<TotalRecaudadoPorMes>> GetTotalRecaudadoSegunMetodoAsync();

        Task<IEnumerable<HistorialPagoPorEstudiante>> GetHistorialPagoPorEstudianteAsync();



    }
}
