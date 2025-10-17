using EscuelaNatacion.Core.Interfaces;
using EscuelaNatacion.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


namespace EscuelaNatacion.Infrastructure.Repositories
{
    public class PagoRepository : IPagoRepository
    {
        private readonly TaskManagerContext _context;

        public PagoRepository(TaskManagerContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Pago>> GetAllPagosAsync()
        {
            var pagos = await _context.Pagos.ToListAsync();
            return pagos;
        }

        public async Task<Pago> GetPagoAsync(int id)
        {
            var pago = await _context.Pagos.FirstOrDefaultAsync(x => x.IdPago == id);
            return pago;
        }

        public async Task<IEnumerable<Pago>> GetPagoByIdEstudianteAsync(int id)
        {
            var pagos = await _context.Pagos.Where(n => n.IdEstudiante == id).ToListAsync();
            return pagos;
        }

        public async Task InsertPagoAsync(Pago pago)
        {
           _context.Pagos.Add(pago);
            await _context.SaveChangesAsync();
        }

        public async Task UpdatePagoAsync(Pago pago)
        {
            _context.Pagos.Update(pago);
            await _context.SaveChangesAsync();
        }
    }
}
