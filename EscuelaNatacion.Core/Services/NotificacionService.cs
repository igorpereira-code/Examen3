using EscuelaNatacion.Core.Interfaces;
using EscuelaNatacion.Infrastructure.Data;

namespace EscuelaNatacion.Core.Services
{
    public class NotificacionService : INotificacionService
    {
        public readonly INotificacionRepository _notificacionRepository;

        public NotificacionService(INotificacionRepository notificacionRepository)
        {
            _notificacionRepository = notificacionRepository;
        }

        public async Task DeleteNotificacionAsync(Notificacion notificacion)
        {
            await _notificacionRepository.DeleteNotificacionAsync(notificacion);

        }

        public async Task<IEnumerable<Notificacion>> GetAllNotificacionesAsync()
        {
            var notificaiones = await _notificacionRepository.GetAllNotificacionesAsync();
            return notificaiones;
        }

        public async Task<Notificacion> GetNotificacionByIdAsync(int id)
        {
            var notificacion = await _notificacionRepository.GetNotificacionByIdAsync(id);
            return notificacion;
        }

        public async Task<IEnumerable<Notificacion>> GetNotificacionByIdEstudianteAsync(int id)
        {
            var notificaciones = await _notificacionRepository.GetNotificacionByIdEstudianteAsync(id);
            return notificaciones;
        }

        public async Task InsertNotificacionAsync(Notificacion notificacion)
        {
            await _notificacionRepository.InsertNotificacionAsync(notificacion);
        }

        public async Task UpdateNotificacionAsync(Notificacion notificacion)
        {
            await _notificacionRepository.UpdateNotificacionAsync(notificacion);
        }
    }
}
