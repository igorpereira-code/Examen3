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
    public class PagoController : ControllerBase
    {
        private readonly IPagoService _pagoService;
        private readonly IMapper _mapper;
        private readonly IValidationService _validationService;

        public PagoController(IPagoService pagoService,
            IMapper mapper,
            IValidationService validationService)
        {
            _pagoService = pagoService;
            _mapper = mapper;
            _validationService = validationService;
        }

        //Get todos los pagos
        /// <summary>
        /// Recupera una lista paginada de pagos como objetos de transferencia de datos segun filtro
        /// </summary>
        /// <param name="pagoQueryFilter">Los filtros se aplican al recuperar los datos como la paginacion y busqueda,
        /// si no se envian los parametros retorna todos los registros</param>
        /// <returns>Coleccion o lista de pagos</returns>
        /// <Response code="200"> Retorna todos los registros</Response>
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(ApiResponse<IEnumerable<PagoDto>>))]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        [HttpGet]
        public async Task<IActionResult> GetAllPagos([FromQuery] PagoQueryFilter pagoQueryFilter)
        {
            try
            {
                var pagos = await _pagoService.GetAllPagosAsync(pagoQueryFilter);
                var pagosDto = _mapper.Map<IEnumerable<PagoDto>>(pagos.Pagination);
                var pagination = new Pagination
                {
                    TotalCount = pagos.Pagination.TotalCount,
                    PageSize = pagos.Pagination.PageSize,
                    CurrentPage = pagos.Pagination.CurrentPage,
                    TotalPages = pagos.Pagination.TotalPages,
                    HasNextPage = pagos.Pagination.HasNextPage,
                    HasPreviousPage = pagos.Pagination.HasPreviousPage
                };

                var response = new ApiResponse<IEnumerable<PagoDto>>(pagosDto)
                {
                    Pagination = pagination,
                    Messages = pagos.Messages
                };

                return StatusCode((int)pagos.StatusCode, response);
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


        //Get all pagos de un estudiante by Id
        /// <summary>
        /// Recupera los datos de los pagos de un estudiante segun su su Id
        /// </summary>
        /// <param name="id">Los filtros se aplican al recuperar los datos del estudiante segun su id, y todas los pagos que este realizo
        /// si no se envia un parametro valido, devuelve una excepcion</param>
        /// <returns>Coleccion o lista de pagos realizados de un estudiante especifico</returns>
        /// <Response code="200"> Retorna todos los registros de un estudiante</Response>
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(ApiResponse<IEnumerable<PagoDto>>))]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        [HttpGet("{id}")]

        public async Task<IActionResult> GetPagosByIdEstudiante (int id)
        {
                var pagos = await _pagoService.GetPagoByIdEstudianteAsync(id);

                var pagosDto = _mapper.Map<IEnumerable<PagoDto>>(pagos);

                var response = new ApiResponse<IEnumerable<PagoDto>>(pagosDto);

                return Ok(response);
            
            
        }



        //Registrar un nuevo pago
        /// <summary>
        /// Permite registrar un pago realizado por un estudiante
        /// </summary>
        /// <param name="pagoDto">Los filtros se aplican a la hora de ingresar los datos de un nuevo pago de un estudiante, segun parametros establecidos,
        /// si se insertan datos no validos, una excepcion es mostrada</param>
        /// <returns>Un nuevo pago registrado</returns>
        /// <Response code="200"> Pago registrado</Response>
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(ApiResponse<IEnumerable<PagoDto>>))]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        [HttpPost("registrar")]
        public async Task<IActionResult> RegistrarPago([FromBody] PagoDto pagoDto)
        { 
            try
            {
                var pago = _mapper.Map<Pago>(pagoDto);
                await _pagoService.InsertPagoAsync(pago);
                var response = new ApiResponse<Pago>(pago);
                return Ok(response);
            }
            catch (Exception)
            {
                return BadRequest("El id del estudiante no es válido");
            }
        }

        //Editar un pago
        /// <summary>
        /// Permite actualizar los datos de un pago existente
        /// </summary>
        /// <param name="pagoDto">Los filtros se aplican a la hora de editar los datos de un pago existente</param>
        /// <returns>Datos del pagomodificado</returns>
        /// <Response code="200"> Pago actualizado</Response>
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(ApiResponse<IEnumerable<PagoDto>>))]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        [HttpPut("editar/{id}")]
        public async Task<IActionResult> EditarPago(int id, [FromBody] PagoDto pagoDto)
        {
            try
            {
                if (id != pagoDto.Id)
                    return BadRequest("El Id del Pago no coincide");

                var pago = await _pagoService.GetPago(id);
                if (pago == null)
                    return NotFound("Pago no encontrado");

                _mapper.Map(pagoDto, pago);
                await _pagoService.UpdatePagoAsync(pago);

                var response = new ApiResponse<Pago>(pago);

                return Ok(response);
            }
            catch (Exception)
            {

                return BadRequest("El id del estudiante no es válido");
            }
        }

        //Obtener El total recaudado segun el metodo de pago
        /// <summary>
        /// Recupera el total de pagos que se realizaron, divididos segun el metodo de pago que se implemento
        /// </summary>
        ///  <param name="TotalPagadoSegunMetodo">Los filtros se aplican a la hora de solicitar la informacion del total ganado filtrado segun el metodo de pago</param>
        /// <returns>Pagos realizados segun su metodo de cancelacion</returns>
        /// <Response code="200"> Registros de los pagos realizados, divididos segun el metodo por el que fueron cancelados</Response>
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(ApiResponse<IEnumerable<TotalPagadoSegunMetodo>>))]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        [HttpGet("recaudado")]
        public async Task<IActionResult> GetTotalPagadoSegunMetodoAsync()
        {
            var pagos = await _pagoService.GetTotalPagadoSegunMetodoAsync();


            var response = new ApiResponse<IEnumerable<TotalPagadoSegunMetodo>>(pagos);

            return Ok(response);
        }

        //Obtener El total recaudado por mes
        /// <summary>
        /// Recupera el total de pagos recibidos, divididos segun el mes en el que fueron cancelados
        /// </summary>
        ///  <param name="TotalRecaudadoPorMes">Los filtros se aplican a la hora de solicitar la informacion del total ganado filtrado segun el mes</param>
        /// <returns>Pagos recibidos segun el mes</returns>
        /// <Response code="200"> Registros de los pagos recibidos segun el mes el que fueron cancelados</Response>
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(ApiResponse<IEnumerable<TotalRecaudadoPorMes>>))]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        [HttpGet("mensual")]
        public async Task<IActionResult> GetTotalRecaudadoSegunMesAsync()
        {
            var pagos = await _pagoService.GetTotalRecaudadoSegunMetodoAsync();


            var response = new ApiResponse<IEnumerable<TotalRecaudadoPorMes>>(pagos);

            return Ok(response);
        }

        //Obtener el historial de pago por estudiante
        /// <summary>
        /// Realiza un resumen de pagos del estudiante, los pagos que realizo y la fecha en la que lo hizo
        /// </summary>
        ///  <param name="HistorialPagoPorEstudiante">Los filtros se aplican a la hora de solicitar la informacion de estudiantes </param>
        /// <returns>Resumen de los registros del estudiante</returns>
        /// <Response code="200"> Resumen de cada uno de los estudiantes </Response>
        [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(ApiResponse<IEnumerable<HistorialPagoPorEstudiante>>))]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        [HttpGet("historial")]
        public async Task<IActionResult> GetHistorialPagoPorEstudianteAsync()
        {
            var estudiantes = await _pagoService.GetHistorialPagoPorEstudianteAsync();


            var response = new ApiResponse<IEnumerable<HistorialPagoPorEstudiante>>(estudiantes);

            return Ok(response);
        }
    }
}
