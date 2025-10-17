using EscuelaNatacion.Core.Interfaces;
using EscuelaNatacion.Infrastructure.Data;

namespace EscuelaNatacion.Core.Services
{
    public class PagoService : IPagoService
    {
        public readonly IPagoRepository _pagoRepository;
        public PagoService(IPagoRepository pagoRepository)
        {
            _pagoRepository = pagoRepository;
        }

        public async Task<IEnumerable<Pago>> GetAllPagosAsync()
        {
            return await _pagoRepository.GetAllPagosAsync();
        }

        public async Task<Pago> GetPago(int id)
        {
            return await _pagoRepository.GetPagoAsync(id);
        }

        public async Task<IEnumerable<Pago>> GetPagoByIdEstudianteAsync(int id)
        {
            var pagos = await _pagoRepository.GetPagoByIdEstudianteAsync(id);
            return pagos;
        }

        public async Task InsertPagoAsync(Pago pago)
        {
            if (pago.FechaPago == null)
                pago.FechaPago = DateOnly.FromDateTime(DateTime.Now);

            if (string.IsNullOrEmpty(pago.Estado))
                pago.Estado = "Pagado";
            await _pagoRepository.InsertPagoAsync(pago);
        }

        public async Task UpdatePagoAsync(Pago pago)
        {
            
            if (pago.FechaPago == null)
                pago.FechaPago = DateOnly.FromDateTime(DateTime.Now);
            if (string.IsNullOrEmpty(pago.Estado))
                pago.Estado = "Pagado";  
            await _pagoRepository.UpdatePagoAsync(pago);
        }
    }
}
