using AutoMapper;
using Azure;
using EscuelaNatacion.Api.Responses;
using EscuelaNatacion.Core.CustomEntities;
using EscuelaNatacion.Core.Interfaces;
using EscuelaNatacion.Infrastructure.Data;
using EscuelaNatacion.Infrastructure.DTOs;
using EscuelaNatacion.Infrastructure.Validators;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using System.Net;


namespace EscuelaNatacion.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CursoController : ControllerBase
    {
        private readonly ICursoService _cursoService;
        private readonly IMapper _mapper;
        private readonly IValidationService _validationService;

        public CursoController(ICursoService cursoService,
            IMapper mapper,
            IValidationService validationService)
        {
            _cursoService = cursoService;
            _mapper = mapper;
            _validationService = validationService;
        }

        //Obtener los cursos 
        [HttpGet]
        public async Task<IActionResult> GetAllCursosA()
        {
            var cursos = await _cursoService.GetAllCursosAsync();

            var cursosDto = _mapper.Map<IEnumerable<CursoDto>>(cursos);

            var response = new ApiResponse<IEnumerable<CursoDto>>(cursosDto);

            return Ok(response);
        }


        //Obtener curso by id y sus estudiantes
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCursoConEstudiantes(int id)
        {
           
              var curso = await _cursoService.GetCursoByIdAsync(id);
                if (curso == null)
                    return NotFound("Curso no encontrado");

                var cursoDto = new CursoConEstudiantes
                {
                    IdCurso = curso.IdCurso,
                    Nombre = curso.Nombre,
                    Descripcion = curso.Descripcion,
                    Horario = curso.Horario,
                    CuotaMensual = curso.CuotaMensual,
                    Estado = curso.Estado,
                    EstudiantesIds = curso.Estudiantes.Select(e => e.IdEstudiante).ToList()
                };

                var response = new ApiResponse<CursoConEstudiantes>(cursoDto);
                return Ok(response);
            
            
        }



        //Actualizar un curso
        
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCurso(int id, [FromBody] CursoDto cursoDto)
        {
            if (id != cursoDto.IdCurso)
                return BadRequest("El Id del Curso no coincide");

            var curso = await _cursoService.GetCursoByIdAsync(id);
            if (curso == null)
                return NotFound("Curso no encontrado");

            _mapper.Map(cursoDto, curso);
            await _cursoService.UpdateCursoAsync(curso);

            var cursoResponse = _mapper.Map<CursoDto>(curso);
            var response = new ApiResponse<CursoDto>(cursoResponse);

            return Ok(response);
        }


    }
}
