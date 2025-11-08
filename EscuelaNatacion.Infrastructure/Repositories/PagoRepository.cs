using EscuelaNatacion.Core.CustomEntities.Queries;
using EscuelaNatacion.Core.Interfaces;
using EscuelaNatacion.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


namespace EscuelaNatacion.Infrastructure.Repositories
{
    public class PagoRepository : BaseRepository<Pago>, IPagoRepository
    {
        //private readonly TaskManagerContext _context;
        private readonly IDapperContext _dapper;

        public PagoRepository(TaskManagerContext context, IDapperContext dapper) : base(context)
        {
            //_context = context;
            _dapper = dapper;
        }

        public async Task<Pago> GetPagoAsync(int id)
        {
            var pago = await _entities.FirstOrDefaultAsync(x => x.Id == id);
            return pago;
        }

        public async Task<IEnumerable<Pago>> GetPagoByIdEstudianteAsync(int id)
        {
            var pagos = await _entities.Where(n => n.IdEstudiante == id).ToListAsync();
            return pagos;
        }

        //Queries
        public async Task<IEnumerable<TotalPagadoSegunMetodo>> GetTotalPagadoSegunMetodoAsync()
        {
            try
            {
                var sql = Queries.Queries.TotalPagadoPorMetodoDePago;

                return await _dapper.QueryAsync<TotalPagadoSegunMetodo>(sql);
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }

        public async Task<IEnumerable<TotalRecaudadoPorMes>> GetTotalRecaudadoSegunMetodoAsync()
        {
            try
            {
                var sql = Queries.Queries.TotalRecaudadoPorMes;

                return await _dapper.QueryAsync<TotalRecaudadoPorMes>(sql);
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }

        public async Task<IEnumerable<HistorialPagoPorEstudiante>> GetHistorialPagoPorEstudianteAsync()
        {
            try
            {
                var sql = Queries.Queries.HistorialPagoPorEstudiante;

                return await _dapper.QueryAsync<HistorialPagoPorEstudiante>(sql);
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }

        /*public async Task<IEnumerable<Pago>> GetAllPagosAsync()
        {
            var pagos = await _context.Pagos.ToListAsync();
            return pagos;
        }*/
        /*public async Task InsertPagoAsync(Pago pago)
        {
           _context.Pagos.Add(pago);
            await _context.SaveChangesAsync();
        }*/

        /*public async Task UpdatePagoAsync(Pago pago)
        {
            _context.Pagos.Update(pago);
            await _context.SaveChangesAsync();
        }*/
    }
}
