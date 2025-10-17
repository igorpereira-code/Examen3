using EscuelaNatacion.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscuelaNatacion.Core.Interfaces
{
    public interface IPagoRepository
    {
        Task<IEnumerable<Pago>> GetAllPagosAsync();

        Task<Pago> GetPagoAsync(int id);


        Task InsertPagoAsync(Pago pago);

        Task UpdatePagoAsync(Pago pago);

        Task<IEnumerable<Pago>> GetPagoByIdEstudianteAsync(int id);



    }
}
