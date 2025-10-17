using EscuelaNatacion.Infrastructure.Data;

namespace EscuelaNatacion.Core.Interfaces
{
    public interface IEstudianteRepository
    {
        Task<IEnumerable<Estudiante>> GetAllEstudiantesAsync();

        Task<Estudiante> GetEstudianteByIdAsync(int id);


        Task InsertEstudianteAsync(Estudiante estudiante);

        Task UpdateEstudianteAsync(Estudiante estudiante);

        Task DeleteEstudianteAsync(Estudiante estudiante);
        Task<bool> CursoExisteAsync(int idCurso);

    }
}
