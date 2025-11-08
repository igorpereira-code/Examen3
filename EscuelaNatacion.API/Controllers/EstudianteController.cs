using AutoMapper;
using EscuelaNatacion.Api.Responses;
using EscuelaNatacion.Core.CustomEntities;
using EscuelaNatacion.Core.CustomEntities.Queries;
using EscuelaNatacion.Core.Interfaces;
using EscuelaNatacion.Core.QueryFilters;
using EscuelaNatacion.Core.Services;
using EscuelaNatacion.Infrastructure.Data;
using EscuelaNatacion.Infrastructure.DTOs;
using EscuelaNatacion.Infrastructure.Validators;
using Microsoft.AspNetCore.Mvc;
using System.Net;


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
        /// <summary>
        /// Recupera una lista paginada de estudiantes como objetos de transferencia de datos segun filtro
        /// </summary>
        /// <param name="estudianteQueryFilter">Los filtros se aplican al recuperar los datos como la paginacion y busqueda,
        /// si no se envian los parametros retorna todos los registros</param>
        /// <returns>Coleccion o lista de estudiantes</returns>
        /// <Response code="200"> Retorna todos los registros</Response>
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(ApiResponse<IEnumerable<EstudianteDto>>))]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]

        [HttpGet]

        public async Task<IActionResult> GetAllEstudiantes([FromQuery] EstudianteQueryFilter estudianteQueryFilter)
        {
            try 
            {
            var estudiantes = await _estudianteService.GetAllEstudiantesAsync(estudianteQueryFilter);
            var estudiantesDto = _mapper.Map<IEnumerable<EstudianteDto>>(estudiantes.Pagination);
                var pagination = new Pagination
                {
                    TotalCount = estudiantes.Pagination.TotalCount,
                    PageSize = estudiantes.Pagination.PageSize,
                    CurrentPage = estudiantes.Pagination.CurrentPage,
                    TotalPages = estudiantes.Pagination.TotalPages,
                    HasNextPage = estudiantes.Pagination.HasNextPage,
                    HasPreviousPage = estudiantes.Pagination.HasPreviousPage
                };

                var response = new ApiResponse<IEnumerable<EstudianteDto>>(estudiantesDto)
                {
                    Pagination = pagination,
                    Messages = estudiantes.Messages
                };

                return StatusCode((int)estudiantes.StatusCode, response);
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

        //Obtener estudiante por ID
        /// <summary>
        /// Recupera el registro de un estudiantes según el id ingresado
        /// </summary>
        /// <param name="id">Los filtros se aplican al recuperar el registro de un estudiante segun su Id</param>
        /// <returns>Un estudiante y sus datos respectivos</returns>
        /// <Response code="200"> Retorna un registro</Response>
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(ApiResponse<IEnumerable<EstudianteDto>>))]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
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
        /// <summary>
        /// Permite registrar a un nuevo estudiante
        /// </summary>
        /// <param name="estudianteDto">Los filtros se aplican a la hora de ingresar los datos de un estudiante nuevo, segun parametros establecidos</param>
        /// <returns>Un nuevo estudiante registrado</returns>
        /// <Response code="200"> Estudiante registrado</Response>
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(ApiResponse<IEnumerable<EstudianteDto>>))]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]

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

        /// <summary>
        /// Permite actualizar los datos de un estudiante existente
        /// </summary>
        /// <param name="estudianteDto">Los filtros se aplican a la hora de editar los datos de un estudiante existente</param>
        /// <returns>Datos del estudiante modificado</returns>
        /// <Response code="200"> Estudiante actualizado</Response>
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(ApiResponse<IEnumerable<EstudianteDto>>))]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        [HttpPut("editar/{id}")]
        public async Task<IActionResult> EditarEstudiante(int id, [FromBody] EstudianteDto estudianteDto)
        {
            try
            {
                var estudiante = await _estudianteService.GetEstudianteByIdAsync(id);
                if (estudiante == null)
                    return NotFound("El estudiante no fue encontrado");

                if (estudianteDto.Id != 0 && estudianteDto.Id != id)
                    return BadRequest("El ID del body no coincide con el ID de la URL");

                estudianteDto.Id = id;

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
        /// <summary>
        /// Permite eliminar un estudiante y todos sus registros asociados
        /// </summary>
        /// <param name="id">Los filtros se aplican a la hora de ingresar el id de un estudiante y confirmar su eliminacion, en caso de que no exista el estudiante una excepcion es lanzada</param>
        /// <returns>Datos del estudiante modificado</returns>
        /// <Response code="204"> El estudiante fue eliminado</Response>
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(ApiResponse<IEnumerable<EstudianteDto>>))]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        [HttpDelete("eliminar/{id}")]

        public async Task<IActionResult> EliminarEstudiante(int id)
        {
            var estudiante = await _estudianteService.GetEstudianteByIdAsync(id);
            if (estudiante == null)
                return NotFound("El id del estudiante no fue encontrado");
            await _estudianteService.DeleteEstudianteAsync(estudiante);
            return NoContent();
        }

        //Obtener Estudiantes Activos Por Genero
        /// <summary>
        /// Recupera a los estudiantes que se encuentran activos separados por genero en ese momento
        /// </summary>
        ///  <param name="EstudiantesActivosPorGenero">Los filtros se aplican a la hora de solicitar la informacion de estudiantes activos</param>
        /// <returns>Registro de los estudiantes activos</returns>
        /// <Response code="200"> Registros de los estudiantes que se encuentran activos divididos segun su genero</Response>
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(ApiResponse<IEnumerable<EstudiantesActivosPorGenero>>))]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        [HttpGet("estudiantesActivos")]
        public async Task<IActionResult> GetEstudiantesActivosAsync()
        {
            var estudiantes = await _estudianteService.GetEstudiantesActivosPorGeneroAsync();


            var response = new ApiResponse<IEnumerable<EstudiantesActivosPorGenero>>(estudiantes);

            return Ok(response);
        }

        //Obtener Estudiantes Activos Por Genero
        /// <summary>
        /// Realiza un resumen de cada estudiante: Notificaciones enviadas, pagos realizados, curso al que esta inscrito
        /// </summary>
        ///  <param name="ResumenEstudiante">Los filtros se aplican a la hora de solicitar la informacion de estudiantes </param>
        /// <returns>Resumen de los registros del estudiante</returns>
        /// <Response code="200"> Resumen de cada uno de los estudiantes </Response>
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(ApiResponse<IEnumerable<ResumenEstudiante>>))]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        [HttpGet("resumen")]
        public async Task<IActionResult> GetResumenEstudianteAsync()
        {
            var estudiantes = await _estudianteService.GetResumenEstudianteAsync();


            var response = new ApiResponse<IEnumerable<ResumenEstudiante>>(estudiantes);

            return Ok(response);
        }

        //Obtener Estudiantes que generan mas ganancias
        /// <summary>
        /// Realiza un analisis sibre los estudiantes y cuales generan mas ganancias para la escuela
        /// </summary>
        ///  <param name="EstudiantesQueGeneranMasGanancias">Los filtros se aplican a la hora de solicitar la informacion de estudiantes </param>
        /// <returns>Registro de los estudiantes que generan mas ganancias</returns>
        /// <Response code="200"> Registro de los estudiantes que generan mas ganancias </Response>
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(ApiResponse<IEnumerable<EstudiantesQueGeneranMasGanancias>>))]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        [HttpGet("ganancias")]
        public async Task<IActionResult> GetEstudiantesQueGeneranMasGananciasAsync()
        {
            var estudiantes = await _estudianteService.GetEstudiantesQueGeneranMasGananciasAsync();


            var response = new ApiResponse<IEnumerable<EstudiantesQueGeneranMasGanancias>>(estudiantes);

            return Ok(response);
        }


    }
}
