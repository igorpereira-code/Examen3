using AutoMapper;
using EscuelaNatacion.Api.Responses;
using EscuelaNatacion.Core.Interfaces;
using EscuelaNatacion.Infrastructure.Data;
using EscuelaNatacion.Infrastructure.DTOs;
using EscuelaNatacion.Infrastructure.Validators;
using Microsoft.AspNetCore.Mvc;


namespace EscuelaNatacion.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class EstudianteController : ControllerBase
    {
        private readonly IEstudianteService _estudianteService;
        private readonly IMapper _mapper;
        private readonly IValidationService _validationService;

        public EstudianteController(IEstudianteService estudianteService,
            IMapper mapper,
            IValidationService validationService)
        {
            _estudianteService = estudianteService;
            _mapper = mapper;
            _validationService = validationService;
        }

        //Obtener Todos los estudiantes
        [HttpGet]

        public async Task<IActionResult> GetAllEstudiantes()
        {
            var estudiantes = await _estudianteService.GetAllEstudiantesAsync();
            var estudiantesDto = _mapper.Map<IEnumerable<EstudianteDto>>(estudiantes);
            var response = new ApiResponse<IEnumerable<EstudianteDto>>(estudiantesDto);
            return Ok(response);
        }

        //Obtener estudiante por ID
        [HttpGet("{id}")]

        public async Task<IActionResult> GetEstudianteById(int id)
        {
                var estudiante = await _estudianteService.GetEstudianteByIdAsync(id);
                if (estudiante == null) 
                    return NotFound("El estudiante no fue encontrado");
                var estudianteDto = _mapper.Map<EstudianteDto>(estudiante);
                var response = new ApiResponse<EstudianteDto>(estudianteDto);
                return Ok(response);
            
            
        }
        // Registrar Nuevo Estudiante
        [HttpPost("nuevo")]
        public async Task<IActionResult> InsertNuevoEstudiante([FromBody] EstudianteDto estudianteDto)
        {
            try
            {
                var estudiante = _mapper.Map<Estudiante>(estudianteDto);
                await _estudianteService.InsertEstudianteAsync(estudiante);
                var response = new ApiResponse<Estudiante>(estudiante);
                return Ok(response);
            }
            catch (Exception)
            {
                return BadRequest("El id del Curso ingresado no existe");
            }
        }


        //Modificar estudiante
        [HttpPut("editar/{id}")]
        public async Task<IActionResult> EditarEstudiante(int id, [FromBody] EstudianteDto estudianteDto)
        {
            try
            {
                var estudiante = await _estudianteService.GetEstudianteByIdAsync(id);
                if (estudiante == null)
                    return NotFound("El estudiante no fue encontrado");

                if (estudianteDto.IdEstudiante != 0 && estudianteDto.IdEstudiante != id)
                    return BadRequest("El ID del body no coincide con el ID de la URL");

                estudianteDto.IdEstudiante = id;

                _mapper.Map(estudianteDto, estudiante);
                await _estudianteService.UpdateEstudianteAsync(estudiante);

                var response = new ApiResponse<Estudiante>(estudiante);
                return Ok(response);
            }
            catch (Exception)
            {

                return BadRequest(("El id del Curso ingresado no existe"));
            }
        }


        //Eliminar Estudiante
        [HttpDelete("eliminar/{id}")]

        public async Task<IActionResult> EliminarEstudiante(int id)
        {
            var estudiante = await _estudianteService.GetEstudianteByIdAsync(id);
            if (estudiante == null)
                return NotFound("El id del estudiante no fue encontrado");
            await _estudianteService.DeleteEstudianteAsync(estudiante);
            return NoContent();
        }
    }
}
