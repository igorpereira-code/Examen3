using EscuelaNatacion.Infrastructure.Data;

namespace EscuelaNatacion.Core.Interfaces
{
    public interface ICursoRepository
    {
        Task<IEnumerable<Curso>> GetAllCursosAsync();

        Task<Curso> GetCursoByIdAsync(int id);

        Task UpdateCursoAsync(Curso curso); 
    }
}
