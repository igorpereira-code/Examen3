using EscuelaNatacion.Core.Interfaces;
using EscuelaNatacion.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EscuelaNatacion.Infrastructure.Repositories
{
    public class NotificacionRepository : INotificacionRepository
    {
        private readonly TaskManagerContext _context;

        public NotificacionRepository(TaskManagerContext context)
        {
            _context = context;
        }

        public async Task DeleteNotificacionAsync(Notificacion notificacion)
        {
            _context.Remove(notificacion);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Notificacion>> GetAllNotificacionesAsync()
        {
            var notificaciones = await _context.Notificacions.ToListAsync();
            return notificaciones;
        }

        public async Task<Notificacion> GetNotificacionByIdAsync(int id)
        {
            var notificaion = await _context.Notificacions.FirstOrDefaultAsync(x => x.IdNotificacion == id);
            return notificaion;
        }

        public async Task<IEnumerable<Notificacion>> GetNotificacionByIdEstudianteAsync(int id)
        {
            var notificaciones = await _context.Notificacions.Where(n => n.IdEstudiante == id).ToListAsync();
            return notificaciones;

        }

        public async Task InsertNotificacionAsync(Notificacion notificacion)
        {
            _context.Add(notificacion);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateNotificacionAsync(Notificacion notificacion)
        {
            _context.Update(notificacion);
            await _context.SaveChangesAsync();
        }
    }
}
