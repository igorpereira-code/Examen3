using EscuelaNatacion.Core.Interfaces;
using EscuelaNatacion.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
namespace EscuelaNatacion.Infrastructure.Repositories
{
    public class CursoRepository : ICursoRepository
    {
        private readonly TaskManagerContext _context;

        public CursoRepository(TaskManagerContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Curso>> GetAllCursosAsync()
        {
            var cursos = await _context.Cursos.ToListAsync();
            return cursos;
        }

        public async Task<Curso> GetCursoByIdAsync(int id)
        {
            var curso = await _context.Cursos
     .Include(c => c.Estudiantes)
     .FirstOrDefaultAsync(x => x.IdCurso == id);
            return curso;
        }

        public async Task UpdateCursoAsync(Curso curso)
        {
            await _context.SaveChangesAsync(); 
        }

    }
}
