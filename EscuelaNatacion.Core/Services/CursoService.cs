using EscuelaNatacion.Core.Interfaces;
using EscuelaNatacion.Infrastructure.Data;

namespace EscuelaNatacion.Core.Services
{
    public class CursoService : ICursoService
    {
        public readonly ICursoRepository _cursoRepository;

        public CursoService(ICursoRepository cursoRepository)
        {
            _cursoRepository = cursoRepository;
        }

        public async Task<IEnumerable<Curso>> GetAllCursosAsync()
        {
            return await _cursoRepository.GetAllCursosAsync();
        }

        public async Task<Curso> GetCursoByIdAsync(int id)
        {
            return await _cursoRepository.GetCursoByIdAsync(id);
        }

        public async Task UpdateCursoAsync(Curso curso)
        {
            await _cursoRepository.UpdateCursoAsync(curso);
        }

    }
}
