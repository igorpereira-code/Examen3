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
    public class NotificacionController : ControllerBase
    {
        private readonly INotificacionService _notificacionService;
        private readonly IMapper _mapper;
        private readonly IValidationService _validationService;

        public NotificacionController(INotificacionService notificacionService,
            IMapper mapper,
            IValidationService validationService)
        {
            _notificacionService = notificacionService;
            _mapper = mapper;
            _validationService = validationService;
        }
        //Ver todas las notificaciones

        /// <summary>
        /// Recupera una lista paginada de notificaciones como objetos de transferencia de datos segun filtro
        /// </summary>
        /// <param name="notificacionQueryFilter">Los filtros se aplican al recuperar los datos como la paginacion y busqueda,
        /// si no se envian los parametros retorna todos los registros</param>
        /// <returns>Coleccion o lista de notificaciones</returns>
        /// <Response code="200"> Retorna todos los registros</Response>
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(ApiResponse<IEnumerable<NotificacionDto>>))]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        [HttpGet]
        public async Task<IActionResult> GetAllNotificaciones([FromQuery] NotificacionQueryFilter notificacionQueryFilter)
        {
            try
            {
                var notificaciones = await _notificacionService.GetAllNotificacionesAsync(notificacionQueryFilter);
                var notificacionesDto = _mapper.Map<IEnumerable<NotificacionDto>>(notificaciones.Pagination);
                var pagination = new Pagination
                {
                    TotalCount = notificaciones.Pagination.TotalCount,
                    PageSize = notificaciones.Pagination.PageSize,
                    CurrentPage = notificaciones.Pagination.CurrentPage,
                    TotalPages = notificaciones.Pagination.TotalPages,
                    HasNextPage = notificaciones.Pagination.HasNextPage,
                    HasPreviousPage = notificaciones.Pagination.HasPreviousPage
                };

                var response = new ApiResponse<IEnumerable<NotificacionDto>>(notificacionesDto)
                {
                    Pagination = pagination,
                    Messages = notificaciones.Messages
                };

                return StatusCode((int)notificaciones.StatusCode, response);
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

        //Get las notificaciones segun es id del estudiante
        /// <summary>
        /// Recupera los datos de las notificaciones de un estudiante segun su su Id
        /// </summary>
        /// <param name="id">Los filtros se aplican al recuperar los datos del estudiante segun su id, y todas las notificaciones que este tiene
        /// si no se envia un parametro valido, devuelve una excepcion</param>
        /// <returns>Coleccion o lista de notificaciones de un estudiante especifico</returns>
        /// <Response code="200"> Retorna todos los registros de un estudiante</Response>
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(ApiResponse<IEnumerable<NotificacionDto>>))]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetNotificacionesSById(int id)
        {
            var notificaciones = await _notificacionService.GetNotificacionByIdEstudianteAsync(id);
            var notificacionesDto = _mapper.Map<IEnumerable<NotificacionDto>>(notificaciones);
            var response = new ApiResponse<IEnumerable<NotificacionDto>>(notificacionesDto);

            return Ok(response);

        }

        //Realizar Notificacion
        /// <summary>
        /// Realiza el registro de una notificacion a un estudiante
        /// </summary>
        /// <param name="id">Los filtros se aplican al encontrar al estudiante al que se le esta mandando la informacion
        /// si no se envia un parametro valido(id del estudiante), devuelve una excepcion</param>
        /// <returns>Registro de un estudiante especifico</returns>
        /// <Response code="200"> Retorna todos los registros de un estudiante</Response>
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(ApiResponse<IEnumerable<NotificacionDto>>))]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]

        [HttpPost("nueva")]
        public async Task<IActionResult> RedactarNotificacion([FromBody] NotificacionDto notificacionDto)
        {
            try
            {
                var notificacion = _mapper.Map<Notificacion>(notificacionDto);
                await _notificacionService.InsertNotificacionAsync(notificacion);
                var response = new ApiResponse<Notificacion>(notificacion);
                return Ok(response);
            }
            catch (Exception)
            {

                return BadRequest("El id del estudiante no es válido");
            }
        }

        //Editar Notificacion

        /// <summary>
        /// Permite actualizar los datos de una notificacion existente
        /// </summary>
        /// <param name="notificacionDto">Los filtros se aplican a la hora de editar los datos de una notificacion existente,
        /// si se envian parametros invalidos retorna una excepcion</param>
        /// <returns>Datos de la notificacion modificada</returns>
        /// <Response code="200"> Notificacion actualizada</Response>
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(ApiResponse<IEnumerable<EstudianteDto>>))]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        [HttpPut("editar/{id}")]
        public async Task<IActionResult> EditarNotificacion(int id, [FromBody] NotificacionDto notificacionDto)
        {
            try
            {
                if (id != notificacionDto.Id)
                return BadRequest("El Id de la Notificacion no coincide");

            var notificacion = await _notificacionService.GetNotificacionByIdAsync(id);
            if (notificacion == null)
                return NotFound("Notificacion no encontrada");

            _mapper.Map(notificacionDto, notificacion);
            await _notificacionService.UpdateNotificacionAsync(notificacion);

            var response = new ApiResponse<Notificacion>(notificacion);

            return Ok(response); 

            }
            catch (Exception)
            {

                return BadRequest("El id del estudiante no es válido");
            }
        }

        //Eliminar Notificacion
        /// <summary>
        /// Permite eliminar una notificacion enviada
        /// </summary>
        /// <param name="id">Los filtros se aplican a la hora de ingresar el id de una notificacion y confirmar su eliminacion, en caso de que no exista la notificacion una excepcion es lanzada</param>
        /// <returns>Datos de la notificacion modificada</returns>
        /// <Response code="204"> Notificacion fue eliminada</Response>
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(ApiResponse<IEnumerable<EstudianteDto>>))]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        [HttpDelete("eliminar/{id}")]

        public async Task<IActionResult> EliminarNotificacion(int id)
        {
            var notificacion = await _notificacionService.GetNotificacionByIdAsync(id);
            if (notificacion == null)
                return BadRequest("Notificacion no encontrada");

            await _notificacionService.DeleteNotificacionAsync(notificacion);
            return NoContent();

        }

        //Obtener Estudiantes Con mas notificaciones enviadas
        /// <summary>
        /// Recupera a los estudiantes con la cantidad de notificaciones enviadas ordenadas de mayor cantidad a menor
        /// </summary>
        ///  <param name="EstudiantesConMasNotificacionesEnviadas">Los filtros se aplican a la hora de solicitar la informacion de la cantidad de notificaciones asociadas a cada estudiante</param>
        /// <returns>Registro de los estudiantes activos</returns>
        /// <Response code="200"> Registros de los estudiantes y la cantidad de notificaciones que se le enviaron</Response>
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(ApiResponse<IEnumerable<EstudiantesConMasNotificacionesEnviadas>>))]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        [HttpGet("enviadas")]
        public async Task<IActionResult> GetEstudiantesConNotificacionesEnviadasAsync()
        {
            var notificaciones = await _notificacionService.GetEstudiantesConMasNotificacionesEnviadasAsync();


            var response = new ApiResponse<IEnumerable<EstudiantesConMasNotificacionesEnviadas>>(notificaciones);

            return Ok(response);
        }

        //Obtener la cantidad de notificaciones enviadas segun el Tipo
        /// <summary>
        /// Recupera el tipo de notificaciones enviadas y la cantidad de cada una
        /// </summary>
        ///  <param name="NotificacionesEnviadasPorTipo">Los filtros se aplican a la hora de solicitar la informacion de la cantidad de notificaciones enviadas segun el tipo</param>
        /// <returns>Registro de Notificaciones enviadas segun el tipo</returns>
        /// <Response code="200"> Cantidad de notificaciones enviadas separadas seegun el tipo </Response>
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(ApiResponse<IEnumerable<NotificacionesEnviadasPorTipo>>))]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        [HttpGet("tipo")]
        public async Task<IActionResult> GetNotificacionesEnviadasPorTipoAsync()
        {
            var notificaciones = await _notificacionService.GetNotificacionesEnviadasPorTipoAsync();

            var response = new ApiResponse<IEnumerable<NotificacionesEnviadasPorTipo>>(notificaciones);

            return Ok(response);
        }

        //Obtener los estudiantes que no recibieron ninguna notificacion
        /// <summary>
        /// Recupera los estudiantes que no recibieron ninguna notificacion
        /// </summary>
        ///  <param name="EstudiantesSinNotificaciones">Los filtros se aplican a la hora de solicitar la informacion de los estudiantes que no recibieron ninguna notificacion</param>
        /// <returns>Registro de Estudiantes sin notificaciones</returns>
        /// <Response code="200"> Registro de Estudiantes sin notificaciones </Response>
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(ApiResponse<IEnumerable<EstudiantesSinNotificaciones>>))]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        [HttpGet("sinNotificacion")]
        public async Task<IActionResult> GetEstudiantesSinNotificacionesAsync()
        {
            var notificaciones = await _notificacionService.GetEstudiantesSinNotificacionesAsync();

            var response = new ApiResponse<IEnumerable<EstudiantesSinNotificaciones>>(notificaciones);

            return Ok(response);
        }
    }
}
