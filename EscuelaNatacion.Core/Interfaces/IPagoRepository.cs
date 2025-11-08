using EscuelaNatacion.Core.CustomEntities.Queries;
using EscuelaNatacion.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscuelaNatacion.Core.Interfaces
{
    public interface IPagoRepository : IBaseRepository<Pago>
    {

        Task<Pago> GetPagoAsync(int id);

        Task<IEnumerable<Pago>> GetPagoByIdEstudianteAsync(int id);

        //Queries
        Task<IEnumerable<TotalPagadoSegunMetodo>> GetTotalPagadoSegunMetodoAsync();
        Task<IEnumerable<TotalRecaudadoPorMes>> GetTotalRecaudadoSegunMetodoAsync();

        Task<IEnumerable<HistorialPagoPorEstudiante>> GetHistorialPagoPorEstudianteAsync();


        /*------------------*/
        //Task<IEnumerable<Pago>> GetAllPagosAsync();

        //Task InsertPagoAsync(Pago pago);

        //Task UpdatePagoAsync(Pago pago);



    }
}
