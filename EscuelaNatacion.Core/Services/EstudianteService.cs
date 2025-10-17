using EscuelaNatacion.Core.Interfaces;
using EscuelaNatacion.Infrastructure.Data;

namespace EscuelaNatacion.Core.Services
{
    public class EstudianteService :IEstudianteService
    {
        public readonly IEstudianteRepository _estudianteRepository;

        public EstudianteService(IEstudianteRepository estudianteRepository)
        {
            _estudianteRepository = estudianteRepository;
        }

        public async Task DeleteEstudianteAsync(Estudiante estudiante)
        {
            await _estudianteRepository.DeleteEstudianteAsync(estudiante);
        }

        public async Task<IEnumerable<Estudiante>> GetAllEstudiantesAsync()
        {
            return await _estudianteRepository.GetAllEstudiantesAsync();
        }

        public async Task<Estudiante> GetEstudianteByIdAsync(int id)
        {
            return await _estudianteRepository.GetEstudianteByIdAsync(id);
        }

        public async Task InsertEstudianteAsync(Estudiante estudiante)
        {
            await _estudianteRepository.InsertEstudianteAsync(estudiante);
        }



        public async Task UpdateEstudianteAsync(Estudiante estudiante)
        {
            await _estudianteRepository.UpdateEstudianteAsync(estudiante);

        }
    }
}
