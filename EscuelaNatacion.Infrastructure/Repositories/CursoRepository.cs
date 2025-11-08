using EscuelaNatacion.Core.CustomEntities;
using EscuelaNatacion.Core.CustomEntities.Queries;
using EscuelaNatacion.Core.Interfaces;
using EscuelaNatacion.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EscuelaNatacion.Infrastructure.Repositories
{
    public class CursoRepository : BaseRepository<Curso>, ICursoRepository
    {
        //private readonly TaskManagerContext _context;
        private readonly IDapperContext _dapper;

        public CursoRepository(TaskManagerContext context, IDapperContext dapper) : base(context)
        {
            //_context = context;
            _dapper = dapper;

        }

        

        public async Task<Curso> GetCursoByIdAsync(int id)
        {
            var curso = await _entities.Include(c => c.Estudiantes)
            .FirstOrDefaultAsync(x => x.Id == id);
            return curso;
        }
        //Queries
        public async Task<IEnumerable<CantidadEstudiantePorCurso>> GetCantidadEstudiantesPorCursoAsync()
        {
            try
            {
                var sql = Queries.Queries.CantidadEstudiantesPorCurso;

                return await _dapper.QueryAsync<CantidadEstudiantePorCurso>(sql);
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }

        public async Task<IEnumerable<IngresosMensualesEsperados>> GetIngresosMensualesEsperadosAsync()
        {
            try
            {
                var sql = Queries.Queries.IngresosEsperadosMensualesPorCurso;

                return await _dapper.QueryAsync<IngresosMensualesEsperados>(sql);
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }

        public async Task<IEnumerable<ComparacionDePagos>> GetComparacionDePagosAsync()
        {
            try
            {
                var sql = Queries.Queries.ComparacionDePagos;

                return await _dapper.QueryAsync<ComparacionDePagos>(sql);
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }

        /* public async Task<IEnumerable<Curso>> GetAllCursosAsync()
         {
             var cursos = await _context.Cursos.ToListAsync();
             return cursos;
         }*/

        /* public async Task UpdateCursoAsync(Curso curso)
         {
             await _context.SaveChangesAsync(); 
         }*/

    }
}
