using EscuelaNatacion.Core.CustomEntities;
using EscuelaNatacion.Core.CustomEntities.Queries;
using EscuelaNatacion.Infrastructure.Data;

namespace EscuelaNatacion.Core.Interfaces
{
    public interface IEstudianteRepository : IBaseRepository<Estudiante>
    {

        Task<Estudiante> GetEstudianteByIdAsync(int id);

        //Task DeleteEstudianteAsync(Estudiante estudiante);
        void Delete(Estudiante estudiante);
        Task<bool> CursoExisteAsync(int idCurso);

        //Queries

        Task<IEnumerable<EstudiantesActivosPorGenero>> GetEstudiantesActivosPorGeneroAsync();
        Task<IEnumerable<ResumenEstudiante>> GetResumenEstudianteAsync();
        Task<IEnumerable<EstudiantesQueGeneranMasGanancias>> GetEstudiantesQueGeneranMasGananciasAsync();



        /*------------------------*/
        //Task<IEnumerable<Estudiante>> GetAllEstudiantesAsync();

        //Task InsertEstudianteAsync(Estudiante estudiante);

        //Task UpdateEstudianteAsync(Estudiante estudiante);

    }
}
