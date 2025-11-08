using AutoMapper;
using EscuelaNatacion.Api.Responses;
using EscuelaNatacion.Core.CustomEntities;
using EscuelaNatacion.Core.CustomEntities.Queries;
using EscuelaNatacion.Core.Interfaces;
using EscuelaNatacion.Core.QueryFilters;
using EscuelaNatacion.Infrastructure.DTOs;
using EscuelaNatacion.Infrastructure.Validators;
using Microsoft.AspNetCore.Mvc;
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
        /// <summary>
        /// Recupera una lista paginada de cursos como objetos de transferencia de datos segun filtro
        /// </summary>
        /// /// <remarks>
        /// Los filtros se aplican al recuperar los cursos como la paginacion y busqueda,
        /// si no se envian los parametros retorna todos los registros
        /// </remarks>
        /// <param name="cursoQueryFilter">Los filtros se aplican al recuperar los cursos como la paginacion y busqueda,
        /// si no se envian los parametros retorna todos los registros</param>
        /// <returns>Coleccion o lista de cursos</returns>
        /// <Response code="200"> Retorna todos los registros</Response>
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(ApiResponse<IEnumerable<CursoDto>>))]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        [HttpGet]
        public async Task<IActionResult> GetAllCursos([FromQuery] CursoQueryFilter cursoQueryFilter)
        {
            try 
            {
                var cursos = await _cursoService.GetAllCursosAsync(cursoQueryFilter);

                var cursosDto = _mapper.Map<IEnumerable<CursoDto>>(cursos.Pagination);
                var pagination = new Pagination
                {
                    TotalCount = cursos.Pagination.TotalCount,
                    PageSize = cursos.Pagination.PageSize,
                    CurrentPage = cursos.Pagination.CurrentPage,
                    TotalPages = cursos.Pagination.TotalPages,
                    HasNextPage = cursos.Pagination.HasNextPage,
                    HasPreviousPage = cursos.Pagination.HasPreviousPage
                };

                var response = new ApiResponse<IEnumerable<CursoDto>>(cursosDto)
                {
                    Pagination = pagination,
                    Messages = cursos.Messages
                };

                return StatusCode((int)cursos.StatusCode, response);
            }
            catch (Exception err)
            {
                var responsePost = new ResponseData()
                {
                    Messages = new Message[] { new() { Type = "Error", Description = err.Message } },
                };
                return StatusCode(500, responsePost);
            }

        }


        //Obtener curso by id y sus estudiantes
        /// <summary>
        /// Recupera un curso segun su respectivo Id, tambien incluye el Id de los estudiantes que estan incluidos en ese curso
        /// </summary>
        /// <param name="id">Los filtros se aplican al recuperar el curso segun el Id, en caso de que se ingrese un Id invalido una excepcion es lanzada
        /// </param>
        /// <returns>Curso, con el Id de estudiantes inscritos</returns>
        /// <Response code="200"> Retorna el registro indicado</Response>
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(ApiResponse<IEnumerable<CursoDto>>))]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCursoConEstudiantes(int id)
        {
           
              var curso = await _cursoService.GetCursoByIdAsync(id);
                if (curso == null)
                    return NotFound("Curso no encontrado");

                var cursoDto = new CursoConEstudiantes
                {
                    IdCurso = curso.Id,
                    Nombre = curso.Nombre,
                    Descripcion = curso.Descripcion,
                    Horario = curso.Horario,
                    CuotaMensual = curso.CuotaMensual,
                    Estado = curso.Estado,
                    EstudiantesIds = curso.Estudiantes.Select(e => e.Id).ToList()
                };

                var response = new ApiResponse<CursoConEstudiantes>(cursoDto);
                return Ok(response);
            
            
        }



        //Actualizar un curso
        /// <summary>
        /// Actualiza los datos de un curso, segun las modificaciones que se realizaron
        /// </summary>
        /// <param name="id">Los filtros se aplican al recuperar el curso segun el Id y las modificaciones desde el body, en caso de que se ingrese un Id invalido una excepcion es lanzada
        /// </param>
        /// <returns>Curso, con el Id de estudiantes inscritos</returns>
        /// <Response code="200"> Retorna el registro actualizado</Response>
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(ApiResponse<IEnumerable<CursoDto>>))]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCurso(int id, [FromBody] CursoDto cursoDto)
        {
            if (id != cursoDto.Id)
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

        //Obtener la cantidad de estudiantes por curso
        /// <summary>
        /// Retorna una query la cual devuelve los datos del curso, con la cantidad de alumnos respectivas de ese curso
        /// </summary>
        /// <param name="CantidadDeEstudiantesPorCurso">Los filtros se aplican al enviar la solicitud y recibir los datos indicados
        /// </param>
        /// <returns>La cantidad de Estudiantes inscritos por Curso</returns>
        /// <Response code="200"> Retorna cursos con los estudiantes inscritos</Response>
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(ApiResponse<IEnumerable<CantidadEstudiantePorCurso>>))]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]

        
        [HttpGet("estudiantesPorCurso")]
        public async Task<IActionResult> GetCantidadEstudiantesPorCursoAsync()
        {
            var cursos = await _cursoService.GetCantidadEstudiantesPorCursoAsync();


            var response = new ApiResponse<IEnumerable<CantidadEstudiantePorCurso>>(cursos);

            return Ok(response);
        }

        //Obtener Ingresos Mensuales Esperados 
        /// <summary>
        /// Retorna una query la cual devuelve el total de ingresos mensuales esperados segun la cantidad de estudiantes inscritos en los cursos
        /// </summary>
        /// <param name="IngresosMensualesEsperados">Los filtros se aplican al enviar la solicitud y recibir los datos indicados
        /// </param>
        /// <returns>El total de ingresos esperados segun la cantidad de estudiantes inscritos a ese curso</returns>
        /// <Response code="200"> Retorna cursos con los estudiantes inscritos</Response>
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(ApiResponse<IEnumerable<IngresosMensualesEsperados>>))]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]

        [HttpGet("ingresosEsperados")]
        public async Task<IActionResult> GetIngresosMensualesEsperadosAsync()
        {
            var cursos = await _cursoService.GetIngresosMensualesEsperadosAsync();


            var response = new ApiResponse<IEnumerable<IngresosMensualesEsperados>>(cursos);

            return Ok(response);
        }

        //Comparacion de pagos
        /// <summary>
        /// Retorna una query la cual retorna una comparacion de pagos, lo que se esperaba, comparado con lo que se recibio
        /// </summary>
        /// <param name="ComparacionDePagos">Los filtros se aplican al enviar la solicitud y recibir los datos indicados
        /// </param>
        /// <returns>Resumen de ingresos esperados y los recibidos segun la cantidad de estudiantes inscritos a ese curso</returns>
        /// <Response code="200"> Retorna cursos con los ingresos esperados y los recibidos segun la cantidad de estudiantes inscritos</Response>
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(ApiResponse<IEnumerable<ComparacionDePagos>>))]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]

        [HttpGet("resumen")]
        public async Task<IActionResult> GetResumenDeComparacionDePagosAsync()
        {
            var cursos = await _cursoService.GetComparacionDePagosAsync();


            var response = new ApiResponse<IEnumerable<ComparacionDePagos>>(cursos);

            return Ok(response);
        }
    }
}
