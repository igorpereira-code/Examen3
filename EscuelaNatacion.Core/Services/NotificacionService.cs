using EscuelaNatacion.Core.CustomEntities;
using EscuelaNatacion.Core.CustomEntities.Queries;
using EscuelaNatacion.Core.Interfaces;
using EscuelaNatacion.Core.QueryFilters;
using EscuelaNatacion.Infrastructure.Data;
using System.Net;

namespace EscuelaNatacion.Core.Services
{
    public class NotificacionService : INotificacionService
    {
        //public readonly INotificacionRepository _notificacionRepository;
        public readonly IUnitOfWork _unitOfWork;

        public NotificacionService(//INotificacionRepository notificacionRepository
                                    IUnitOfWork unitOfWork)
        {
            //_notificacionRepository = notificacionRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<Notificacion> GetNotificacionByIdAsync(int id)
        {
            var notificacion = await _unitOfWork.NotificacionRepository.GetNotificacionByIdAsync(id);
            return notificacion;
        }

        public async Task<IEnumerable<Notificacion>> GetNotificacionByIdEstudianteAsync(int id)
        {
            var notificaciones = await _unitOfWork.NotificacionRepository.GetNotificacionByIdEstudianteAsync(id);
            return notificaciones;
        }
        public async Task DeleteNotificacionAsync(Notificacion notificacion)
        {
            await _unitOfWork.NotificacionRepository.DeleteNotificacionAsync(notificacion);

        }

        public async Task<ResponseData> GetAllNotificacionesAsync(NotificacionQueryFilter filters)
        {
            var notificaciones = await _unitOfWork.NotificacionRepository.GetAll();

            if (filters.Id != null)
            {
                notificaciones = notificaciones.Where(x => x.Id == filters.Id);
            }
            if (filters.IdEstudiante != null)
            {
                notificaciones = notificaciones.Where(x => x.IdEstudiante == filters.IdEstudiante);
            }
            if (filters.Tipo != null)
            {
                notificaciones = notificaciones.Where(x => x.Tipo.ToLower().Contains(filters.Tipo.ToLower()));
            }

            var pagedNotificaciones = PagedList<object>.Create(notificaciones, filters.PageNumber, filters.PageSize);
            if (pagedNotificaciones.Any())
            {
                return new ResponseData()
                {
                    Messages = new Message[] { new() { Type = "Information", Description = "Registros de notificaciones recuperados correctamente" } },
                    Pagination = pagedNotificaciones,
                    StatusCode = HttpStatusCode.OK
                };
            }
            else
            {
                return new ResponseData()
                {
                    Messages = new Message[] { new() { Type = "Warning", Description = "No fue posible recuperar la cantidad de registros" } },
                    Pagination = pagedNotificaciones,
                    StatusCode = HttpStatusCode.OK
                };
            }
        }

        public async Task InsertNotificacionAsync(Notificacion notificacion)
        {
            await _unitOfWork.NotificacionRepository.Add(notificacion);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateNotificacionAsync(Notificacion notificacion)
        {
            await _unitOfWork.NotificacionRepository.Update(notificacion);
            await _unitOfWork.SaveChangesAsync();
        }

        //Queries
        public async Task<IEnumerable<NotificacionesEnviadasPorTipo>> GetNotificacionesEnviadasPorTipoAsync()
        {
            var notificaciones = await _unitOfWork.NotificacionRepository.GetNotificacionesEnviadasPorTipoAsync();

            return notificaciones;
        }

        public async Task<IEnumerable<EstudiantesConMasNotificacionesEnviadas>> GetEstudiantesConMasNotificacionesEnviadasAsync()
        {
            var notificaciones = await _unitOfWork.NotificacionRepository.GetEstudiantesConMasNotificacionesEnviadasAsync();

            return notificaciones;
        }

        public async Task<IEnumerable<EstudiantesSinNotificaciones>> GetEstudiantesSinNotificacionesAsync()
        {
            var notificaciones = await _unitOfWork.NotificacionRepository.GetEstudiantesSinNotificacionesAsync();

            return notificaciones;
        }
    }
}
