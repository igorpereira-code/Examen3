using AutoMapper;
using EscuelaNatacion.Api.Responses;
using EscuelaNatacion.Core.Interfaces;
using EscuelaNatacion.Core.Services;
using EscuelaNatacion.Infrastructure.Data;
using EscuelaNatacion.Infrastructure.DTOs;
using EscuelaNatacion.Infrastructure.Validators;
using Microsoft.AspNetCore.Mvc;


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
        [HttpGet]
        public async Task<IActionResult> GetAllNotificaciones()
        {
            var notificaciones = await _notificacionService.GetAllNotificacionesAsync();
            var notificacionesDto = _mapper.Map<IEnumerable<NotificacionDto>>(notificaciones);
            var response = new ApiResponse<IEnumerable<NotificacionDto>>(notificacionesDto);
             
            return Ok(response);


        }

        //Get las notificaciones segun es id del estudiante
        [HttpGet("{id}")]
        public async Task<IActionResult> GetNotificacionesSById(int id)
        {
            var notificaciones = await _notificacionService.GetNotificacionByIdEstudianteAsync(id);
            var notificacionesDto = _mapper.Map<IEnumerable<NotificacionDto>>(notificaciones);
            var response = new ApiResponse<IEnumerable<NotificacionDto>>(notificacionesDto);

            return Ok(response);

        }
        //Realizar Notificacion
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
        [HttpPut("editar/{id}")]
        public async Task<IActionResult> EditarNotificacion(int id, [FromBody] NotificacionDto notificacionDto)
        {
            try
            {
                if (id != notificacionDto.IdNotificacion)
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
        [HttpDelete("eliminar/{id}")]

        public async Task<IActionResult> EliminarNotificacion(int id)
        {
            var notificacion = await _notificacionService.GetNotificacionByIdAsync(id);
            if (notificacion == null)
                return BadRequest("Notificacion no encontrada");

            await _notificacionService.DeleteNotificacionAsync(notificacion);
            return NoContent();

        }
    }
}
