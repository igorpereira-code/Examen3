using EscuelaNatacion.Core.CustomEntities.Queries;
using EscuelaNatacion.Infrastructure.Data;

namespace EscuelaNatacion.Core.Interfaces
{
    public interface INotificacionRepository : IBaseRepository<Notificacion>
    {

        Task<Notificacion> GetNotificacionByIdAsync(int id);

        Task DeleteNotificacionAsync(Notificacion notificacion);

        Task<IEnumerable<Notificacion>> GetNotificacionByIdEstudianteAsync(int id);

        //Queries

        Task<IEnumerable<NotificacionesEnviadasPorTipo>> GetNotificacionesEnviadasPorTipoAsync();
        Task<IEnumerable<EstudiantesConMasNotificacionesEnviadas>> GetEstudiantesConMasNotificacionesEnviadasAsync();

        Task<IEnumerable<EstudiantesSinNotificaciones>> GetEstudiantesSinNotificacionesAsync();


        /*------------------*/
        //Task<IEnumerable<Notificacion>> GetAllNotificacionesAsync();

        //Task InsertNotificacionAsync(Notificacion notificacion);

        //Task UpdateNotificacionAsync(Notificacion notificacion);
    }
}
