using EscuelaNatacion.Core.CustomEntities;
using EscuelaNatacion.Core.CustomEntities.Queries;
using EscuelaNatacion.Core.Interfaces;
using EscuelaNatacion.Core.QueryFilters;
using EscuelaNatacion.Infrastructure.Data;
using Microsoft.Extensions.Hosting;
using System.Net;

namespace EscuelaNatacion.Core.Services
{
    public class EstudianteService : IEstudianteService
    {
        //public readonly IEstudianteRepository _estudianteRepository;
        public readonly IUnitOfWork _unitOfWork;


        public EstudianteService(//IEstudianteRepository estudianteRepository
                                 IUnitOfWork unitOfWork)
        {
            //_estudianteRepository = estudianteRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task DeleteEstudianteAsync(Estudiante estudiante)
        {
            var pagos = await _unitOfWork.PagoRepository
                .GetPagoByIdEstudianteAsync(estudiante.Id);

            var notificaciones = await _unitOfWork.NotificacionRepository
                .GetNotificacionByIdEstudianteAsync(estudiante.Id);

            _unitOfWork.PagoRepository.RemoveRange(pagos);
            _unitOfWork.NotificacionRepository.RemoveRange(notificaciones);

            _unitOfWork.EstudianteRepository.Remove(estudiante);

            await _unitOfWork.SaveChangesAsync();
        }


        public async Task<Estudiante> GetEstudianteByIdAsync(int id)
        {
            return await _unitOfWork.EstudianteRepository.GetEstudianteByIdAsync(id);
        }

        public async Task<ResponseData> GetAllEstudiantesAsync(EstudianteQueryFilter filters)
        {
            var estudiantes = await _unitOfWork.EstudianteRepository.GetAll();

            if (filters.Id != null)
            {
                estudiantes = estudiantes.Where(x => x.Id == filters.Id);
            }
            if (filters.Genero != null)
            {
                estudiantes = estudiantes.Where(x => x.Genero.ToLower().Contains(filters.Genero.ToLower()));
            }
            if (filters.Nombre != null)
            {
                estudiantes = estudiantes.Where(x => x.Nombres.ToLower().Contains(filters.Nombre.ToLower()));
            }
            if (filters.Telefono != null)
            {
                estudiantes = estudiantes.Where(x => x.Telefono.ToLower().Contains(filters.Telefono.ToLower()));
            }
            if (filters.Correo != null)
            {
                estudiantes = estudiantes.Where(x => x.Correo.ToLower().Contains(filters.Correo.ToLower()));
            }

            var pagedEstudiantes = PagedList<object>.Create(estudiantes, filters.PageNumber, filters.PageSize);
            if (pagedEstudiantes.Any())
            {
                return new ResponseData()
                {
                    Messages = new Message[] { new() { Type = "Information", Description = "Registros de estudiantes recuperados correctamente" } },
                    Pagination = pagedEstudiantes,
                    StatusCode = HttpStatusCode.OK
                };
            }
            else
            {
                return new ResponseData()
                {
                    Messages = new Message[] { new() { Type = "Warning", Description = "No fue posible recuperar la cantidad de registros" } },
                    Pagination = pagedEstudiantes,
                    StatusCode = HttpStatusCode.OK
                };
            }
        }

        

        public async Task InsertEstudianteAsync(Estudiante estudiante)
        {
            await _unitOfWork.EstudianteRepository.Add(estudiante);
            await _unitOfWork.SaveChangesAsync();
        }



        public async Task UpdateEstudianteAsync(Estudiante estudiante)
        {
            await _unitOfWork.EstudianteRepository.Update(estudiante);
            await _unitOfWork.SaveChangesAsync();

        }



        //queries
        public async Task<IEnumerable<EstudiantesActivosPorGenero>> GetEstudiantesActivosPorGeneroAsync()
        {
            var estudiantes = await _unitOfWork.EstudianteRepository.GetEstudiantesActivosPorGeneroAsync();

            return estudiantes;
        }

        public async Task<IEnumerable<ResumenEstudiante>> GetResumenEstudianteAsync()
        {
            var estudiantes = await _unitOfWork.EstudianteRepository.GetResumenEstudianteAsync();

            return estudiantes;
        }

        public async Task<IEnumerable<EstudiantesQueGeneranMasGanancias>> GetEstudiantesQueGeneranMasGananciasAsync()
        {
            var estudiantes = await _unitOfWork.EstudianteRepository.GetEstudiantesQueGeneranMasGananciasAsync();

            return estudiantes;
        }
    }
}
