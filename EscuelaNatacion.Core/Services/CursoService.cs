using EscuelaNatacion.Core.CustomEntities;
using EscuelaNatacion.Core.CustomEntities.Queries;
using EscuelaNatacion.Core.Interfaces;
using EscuelaNatacion.Core.QueryFilters;
using EscuelaNatacion.Infrastructure.Data;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Hosting;
using System.Net;

namespace EscuelaNatacion.Core.Services
{
    public class CursoService : ICursoService
    {
        //public readonly ICursoRepository _cursoRepository;
        //public readonly IBaseRepository<Curso> _cursoRepository;
        public readonly IUnitOfWork _unitOfWork;


        public CursoService(//IBaseRepository<Curso> cursoRepository
                             IUnitOfWork unitOfWork)
        {
            //_cursoRepository = cursoRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<ResponseData> GetAllCursosAsync(CursoQueryFilter filters)
        {
            var cursos = await _unitOfWork.CursoRepository.GetAll();

            if (filters.Id != null)
            {
                cursos = cursos.Where(x => x.Id == filters.Id);
            }
            if (filters.Horario != null)
            {
                cursos = cursos.Where(x => x.Horario.ToLower() == filters.Horario?.ToLower());
            }
            

            var pagedCursos = PagedList<object>.Create(cursos, filters.PageNumber, filters.PageSize);
            if (pagedCursos.Any())
            {
                return new ResponseData()
                {
                    Messages = new Message[] { new() { Type = "Information", Description = "Registros de cursos recuperados correctamente" } },
                    Pagination = pagedCursos,
                    StatusCode = HttpStatusCode.OK
                };
            }
            else
            {
                return new ResponseData()
                {
                    Messages = new Message[] { new() { Type = "Warning", Description = "No fue posible recuperar la cantidad de registros" } },
                    Pagination = pagedCursos,
                    StatusCode = HttpStatusCode.OK
                };
            }
        }


        public async Task<Curso> GetCursoByIdAsync(int id)
        {
             return await _unitOfWork.CursoRepository.GetCursoByIdAsync(id);
            
        }

        public async Task UpdateCursoAsync(Curso curso)
        {
            await _unitOfWork.CursoRepository.Update(curso);
            await _unitOfWork.SaveChangesAsync();
        }

        //Queries
        public async Task<IEnumerable<CantidadEstudiantePorCurso>> GetCantidadEstudiantesPorCursoAsync()
        {
            var cursos = await _unitOfWork.CursoRepository.GetCantidadEstudiantesPorCursoAsync();

            return cursos;
        }

        public async Task<IEnumerable<IngresosMensualesEsperados>> GetIngresosMensualesEsperadosAsync()
        {
            var cursos = await _unitOfWork.CursoRepository.GetIngresosMensualesEsperadosAsync();

            return cursos;
        }

        public async Task<IEnumerable<ComparacionDePagos>> GetComparacionDePagosAsync()
        {
            var cursos = await _unitOfWork.CursoRepository.GetComparacionDePagosAsync();

            return cursos;
        }
    }
}
