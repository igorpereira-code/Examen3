using EscuelaNatacion.Core.CustomEntities;
using EscuelaNatacion.Core.CustomEntities.Queries;
using EscuelaNatacion.Infrastructure.Data;

namespace EscuelaNatacion.Core.Interfaces
{
    public interface ICursoRepository : IBaseRepository<Curso>
    {
        // Task<IEnumerable<Curso>> GetAllCursosAsync();

        //Task UpdateCursoAsync(Curso curso); 
        Task<Curso> GetCursoByIdAsync(int id);

        //Queries

        Task<IEnumerable<CantidadEstudiantePorCurso>> GetCantidadEstudiantesPorCursoAsync();
        Task<IEnumerable<IngresosMensualesEsperados>> GetIngresosMensualesEsperadosAsync();
        Task<IEnumerable<ComparacionDePagos>> GetComparacionDePagosAsync();
    }
}
