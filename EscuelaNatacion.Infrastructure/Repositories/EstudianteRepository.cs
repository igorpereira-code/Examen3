using EscuelaNatacion.Core.CustomEntities.Queries;
using EscuelaNatacion.Core.Interfaces;
using EscuelaNatacion.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EscuelaNatacion.Infrastructure.Repositories
{
    public class EstudianteRepository : BaseRepository<Estudiante>, IEstudianteRepository
    {
        //private readonly TaskManagerContext _context;
        private readonly IDapperContext _dapper;

        public EstudianteRepository(TaskManagerContext context, IDapperContext dapper) : base(context)
        {
            //_context = context;
            _dapper = dapper;
        }


        public async Task<bool> CursoExisteAsync(int idCurso)
        {
            return await _entities.AnyAsync(c => c.Id == idCurso);
        }

        public async Task<Estudiante> GetEstudianteByIdAsync(int id)
        {
            var estudiante = await _entities.FirstOrDefaultAsync(x => x.Id == id);
           
            return estudiante;
        }

        //Queries
        public async Task<IEnumerable<EstudiantesActivosPorGenero>> GetEstudiantesActivosPorGeneroAsync()
        {
            try
            {
                var sql = Queries.Queries.EstudiantesActivosPorGenero;

                return await _dapper.QueryAsync<EstudiantesActivosPorGenero>(sql);
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }

        public async Task<IEnumerable<ResumenEstudiante>> GetResumenEstudianteAsync()
        {
            try
            {
                var sql = Queries.Queries.ResumenEstudiante;

                return await _dapper.QueryAsync<ResumenEstudiante>(sql);
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }

        public void Delete(Estudiante estudiante)
        {
            _entities.Remove(estudiante);
        }

        public async Task<IEnumerable<EstudiantesQueGeneranMasGanancias>> GetEstudiantesQueGeneranMasGananciasAsync()
        {
            try
            {
                var sql = Queries.Queries.EstudiantesQueGeneranMasGanancias;

                return await _dapper.QueryAsync<EstudiantesQueGeneranMasGanancias>(sql);
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }






        /*public async Task<IEnumerable<Estudiante>> GetAllEstudiantesAsync()
       {
           var estudiantes = await _context.Estudiantes.ToListAsync();
           return estudiantes;
       }*/

        /*public async Task InsertEstudianteAsync(Estudiante estudiante)
        {
            _context.Estudiantes.Add(estudiante);
            await _context.SaveChangesAsync();
        }*/

        /*public async Task UpdateEstudianteAsync(Estudiante estudiante)
        {
            _context.Estudiantes.Update(estudiante);
            await _context.SaveChangesAsync();
        }*/


    }
}
