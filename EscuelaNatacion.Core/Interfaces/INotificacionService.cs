using EscuelaNatacion.Core.CustomEntities;
using EscuelaNatacion.Core.CustomEntities.Queries;
using EscuelaNatacion.Core.QueryFilters;
using EscuelaNatacion.Infrastructure.Data;


namespace EscuelaNatacion.Core.Interfaces
{
    public interface INotificacionService
    {
        Task<ResponseData> GetAllNotificacionesAsync(NotificacionQueryFilter filters);

        Task<Notificacion> GetNotificacionByIdAsync(int id);


        Task InsertNotificacionAsync(Notificacion notificacion);

        Task UpdateNotificacionAsync(Notificacion notificacion);

        Task DeleteNotificacionAsync(Notificacion notificacion);

        Task<IEnumerable<Notificacion>> GetNotificacionByIdEstudianteAsync(int id);

        //Queries

        Task<IEnumerable<NotificacionesEnviadasPorTipo>> GetNotificacionesEnviadasPorTipoAsync();
        Task<IEnumerable<EstudiantesConMasNotificacionesEnviadas>> GetEstudiantesConMasNotificacionesEnviadasAsync();

        Task<IEnumerable<EstudiantesSinNotificaciones>> GetEstudiantesSinNotificacionesAsync();


    }
}
