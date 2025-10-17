using EscuelaNatacion.Core.Interfaces;
using EscuelaNatacion.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EscuelaNatacion.Infrastructure.Repositories
{
    public class EstudianteRepository : IEstudianteRepository
    {
        private readonly TaskManagerContext _context;

        public EstudianteRepository(TaskManagerContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Estudiante>> GetAllEstudiantesAsync()
        {
            var estudiantes = await _context.Estudiantes.ToListAsync();
            return estudiantes;
        }

        public async Task<Estudiante> GetEstudianteByIdAsync(int id)
        {
            var estudiante = await _context.Estudiantes.FirstOrDefaultAsync(x => x.IdEstudiante == id);
           
            return estudiante;
        }

        public async Task InsertEstudianteAsync(Estudiante estudiante)
        {
            _context.Estudiantes.Add(estudiante);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateEstudianteAsync(Estudiante estudiante)
        {
            _context.Estudiantes.Update(estudiante);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteEstudianteAsync(Estudiante estudiante)
        {
            // Eliminar pagos asociados
            var pagos = _context.Pagos.Where(p => p.IdEstudiante == estudiante.IdEstudiante);
            _context.Pagos.RemoveRange(pagos);

            // Eliminar notificaciones asociadas
            var notificaciones = _context.Notificacions.Where(n => n.IdEstudiante == estudiante.IdEstudiante);
            _context.Notificacions.RemoveRange(notificaciones);

            // Finalmente eliminar el estudiante
            _context.Estudiantes.Remove(estudiante);
            await _context.SaveChangesAsync();
        }
        public async Task<bool> CursoExisteAsync(int idCurso)
        {
            return await _context.Cursos.AnyAsync(c => c.IdCurso == idCurso);
        }

    }
}
