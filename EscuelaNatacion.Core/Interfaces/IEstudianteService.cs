using EscuelaNatacion.Core.CustomEntities;
using EscuelaNatacion.Core.CustomEntities.Queries;
using EscuelaNatacion.Core.QueryFilters;
using EscuelaNatacion.Infrastructure.Data;

namespace EscuelaNatacion.Core.Interfaces
{
    public interface IEstudianteService
    {
        Task<ResponseData> GetAllEstudiantesAsync(EstudianteQueryFilter filters);

        Task<Estudiante> GetEstudianteByIdAsync(int id);

        Task InsertEstudianteAsync(Estudiante estudiante);

        Task UpdateEstudianteAsync(Estudiante estudiante);

        Task DeleteEstudianteAsync(Estudiante estudiante);

        //Queries

        Task<IEnumerable<EstudiantesActivosPorGenero>> GetEstudiantesActivosPorGeneroAsync();
        Task<IEnumerable<ResumenEstudiante>> GetResumenEstudianteAsync();

        Task<IEnumerable<EstudiantesQueGeneranMasGanancias>> GetEstudiantesQueGeneranMasGananciasAsync();




    }
}
