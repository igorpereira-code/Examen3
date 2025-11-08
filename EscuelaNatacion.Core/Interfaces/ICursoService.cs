using EscuelaNatacion.Core.CustomEntities;
using EscuelaNatacion.Core.CustomEntities.Queries;
using EscuelaNatacion.Core.QueryFilters;
using EscuelaNatacion.Infrastructure.Data;

namespace EscuelaNatacion.Core.Interfaces
{
    public interface ICursoService
    {
        Task<ResponseData> GetAllCursosAsync(CursoQueryFilter filters);

        Task<Curso> GetCursoByIdAsync(int id);

        Task UpdateCursoAsync(Curso curso);

        //Queries
        Task<IEnumerable<CantidadEstudiantePorCurso>> GetCantidadEstudiantesPorCursoAsync();
        Task<IEnumerable<IngresosMensualesEsperados>> GetIngresosMensualesEsperadosAsync();
        Task<IEnumerable<ComparacionDePagos>> GetComparacionDePagosAsync();


    }
}
