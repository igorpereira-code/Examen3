using EscuelaNatacion.Core.CustomEntities.Queries;
using EscuelaNatacion.Core.Interfaces;
using EscuelaNatacion.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EscuelaNatacion.Infrastructure.Repositories
{
    public class NotificacionRepository : BaseRepository<Notificacion>, INotificacionRepository
    {
        //private readonly TaskManagerContext _context;
        private readonly IDapperContext _dapper;

        public NotificacionRepository(TaskManagerContext context, IDapperContext dapper) : base(context) 
        {
            //_context = context;
            _dapper = dapper;
        }

        public async Task DeleteNotificacionAsync(Notificacion notificacion)
        {
           _entities.Remove(notificacion);
            await SaveAsync();
        }

        

        public async Task<Notificacion> GetNotificacionByIdAsync(int id)
        {
            var notificaion = await _entities.FirstOrDefaultAsync(x => x.Id == id);
            return notificaion;
        }

        public async Task<IEnumerable<Notificacion>> GetNotificacionByIdEstudianteAsync(int id)
        {
            var notificaciones = await _entities.Where(n => n.IdEstudiante == id).ToListAsync();
            return notificaciones;

        }

        //Queries
        public async Task<IEnumerable<EstudiantesConMasNotificacionesEnviadas>> GetEstudiantesConMasNotificacionesEnviadasAsync()
        {
            try
            {
                var sql = Queries.Queries.EstudiantesConMasNotificacionesEnviadas;

                return await _dapper.QueryAsync<EstudiantesConMasNotificacionesEnviadas>(sql);
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }
        public async Task<IEnumerable<NotificacionesEnviadasPorTipo>> GetNotificacionesEnviadasPorTipoAsync()
        {
            try
            {
                var sql = Queries.Queries.NotificacionesEnviadasPorTipo;

                return await _dapper.QueryAsync<NotificacionesEnviadasPorTipo>(sql);
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }

        public async Task<IEnumerable<EstudiantesSinNotificaciones>> GetEstudiantesSinNotificacionesAsync()
        {
            try
            {
                var sql = Queries.Queries.EstudiantesSinNotificaciones;

                return await _dapper.QueryAsync<EstudiantesSinNotificaciones>(sql);
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }

        /*public async Task<IEnumerable<Notificacion>> GetAllNotificacionesAsync()
{
  var notificaciones = await _context.Notificacions.ToListAsync();
  return notificaciones;
}*/

        /*public async Task InsertNotificacionAsync(Notificacion notificacion)
        {
            _context.Add(notificacion);
            await _context.SaveChangesAsync();
        }*/

        /*public async Task UpdateNotificacionAsync(Notificacion notificacion)
        {
            _context.Update(notificacion);
            await _context.SaveChangesAsync();
        }*/
    }
}
