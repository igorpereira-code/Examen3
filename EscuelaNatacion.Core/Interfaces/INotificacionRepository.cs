using EscuelaNatacion.Infrastructure.Data;

namespace EscuelaNatacion.Core.Interfaces
{
    public interface INotificacionRepository
    {
        Task<IEnumerable<Notificacion>> GetAllNotificacionesAsync();

        Task<Notificacion> GetNotificacionByIdAsync(int id);


        Task InsertNotificacionAsync(Notificacion notificacion);

        Task UpdateNotificacionAsync(Notificacion notificacion);

        Task DeleteNotificacionAsync(Notificacion notificacion);

        Task<IEnumerable<Notificacion>> GetNotificacionByIdEstudianteAsync(int id);
    }
}
