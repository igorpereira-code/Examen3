using AutoMapper;
using EscuelaNatacion.Api.Responses;
using EscuelaNatacion.Core.Interfaces;
using EscuelaNatacion.Core.Services;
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
        [HttpGet]
        public async Task<IActionResult> GetAllPagos()
        {
            var pagos = await _pagoService.GetAllPagosAsync();

            var pagosDto = _mapper.Map<IEnumerable<PagoDto>>(pagos);

            var response = new ApiResponse<IEnumerable<PagoDto>>(pagosDto);

            return Ok(response);
        }


        //Get all pagos de un estudiante by Id
        [HttpGet("{id}")]

        public async Task<IActionResult> GetPagosByIdEstudiante (int id)
        {
            var pagos = await _pagoService.GetPagoByIdEstudianteAsync(id);
            var pagosDto = _mapper.Map<IEnumerable<PagoDto>>(pagos);
            var response = new ApiResponse<IEnumerable<PagoDto>>(pagosDto);

            return Ok(response);
        }

            

        //Registrar un nuevo pago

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
        [HttpPut("editar/{id}")]
        public async Task<IActionResult> EditarPago(int id, [FromBody] PagoDto pagoDto)
        {
            try
            {
                if (id != pagoDto.IdPago)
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
    }
}
