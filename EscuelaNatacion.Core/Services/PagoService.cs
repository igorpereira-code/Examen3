using EscuelaNatacion.Core.CustomEntities;
using EscuelaNatacion.Core.CustomEntities.Queries;
using EscuelaNatacion.Core.Interfaces;
using EscuelaNatacion.Core.QueryFilters;
using EscuelaNatacion.Infrastructure.Data;
using System.Net;

namespace EscuelaNatacion.Core.Services
{
    public class PagoService : IPagoService
    {
        // public readonly IPagoRepository _pagoRepository;
        public readonly IUnitOfWork _unitOfWork;


        public PagoService(//IPagoRepository pagoRepository
                            IUnitOfWork unitOfWork)
        {
            //_pagoRepository = pagoRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Pago> GetPago(int id)
        {
            return await _unitOfWork.PagoRepository.GetPagoAsync(id);
        }

        public async Task<IEnumerable<Pago>> GetPagoByIdEstudianteAsync(int id)
        {
            var pagos = await _unitOfWork.PagoRepository.GetPagoByIdEstudianteAsync(id);
            return pagos;
        }


        public async Task<ResponseData> GetAllPagosAsync(PagoQueryFilter filters)
        {
            var pagos = await _unitOfWork.PagoRepository.GetAll();

            if (filters.Id != null)
            {
                pagos = pagos.Where(x => x.Id == filters.Id);
            }
            if (filters.IdEstudiante != null)
            {
                pagos = pagos.Where(x => x.IdEstudiante == filters.IdEstudiante);
            }
            if (filters.MesCorrespondiente != null)
            {
                pagos = pagos.Where(x => x.MesCorrespondiente.ToLower().Contains(filters.MesCorrespondiente.ToLower()));
            }
            if (filters.MetodoPago != null)
            {
                pagos = pagos.Where(x => x.MetodoPago.ToLower().Contains(filters.MetodoPago.ToLower()));
            }

            var pagedPagos = PagedList<object>.Create(pagos, filters.PageNumber, filters.PageSize);
            if (pagedPagos.Any())
            {
                return new ResponseData()
                {
                    Messages = new Message[] { new() { Type = "Information", Description = "Registros de pagos recuperados correctamente" } },
                    Pagination = pagedPagos,
                    StatusCode = HttpStatusCode.OK
                };
            }
            else
            {
                return new ResponseData()
                {
                    Messages = new Message[] { new() { Type = "Warning", Description = "No fue posible recuperar la cantidad de registros" } },
                    Pagination = pagedPagos,
                    StatusCode = HttpStatusCode.OK
                };
            }
        }

        public async Task InsertPagoAsync(Pago pago)
        {
            /*if (pago.FechaPago == null)
                pago.FechaPago = DateOnly.FromDateTime(DateTime.Now);

            if (string.IsNullOrEmpty(pago.Estado))
                pago.Estado = "Pagado";
            await _pagoRepository.InsertPagoAsync(pago);*/
            await _unitOfWork.PagoRepository.Add(pago);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdatePagoAsync(Pago pago)
        {

            /*if (pago.FechaPago == null)
                pago.FechaPago = DateOnly.FromDateTime(DateTime.Now);
            if (string.IsNullOrEmpty(pago.Estado))
                pago.Estado = "Pagado";  
            await _pagoRepository.UpdatePagoAsync(pago);*/
            await _unitOfWork.PagoRepository.Update(pago);
            await _unitOfWork.SaveChangesAsync();
        }

        //queries
        public async Task<IEnumerable<TotalPagadoSegunMetodo>> GetTotalPagadoSegunMetodoAsync()
        {
            var pagos = await _unitOfWork.PagoRepository.GetTotalPagadoSegunMetodoAsync();

            return pagos;
        }

        public async Task<IEnumerable<TotalRecaudadoPorMes>> GetTotalRecaudadoSegunMetodoAsync()
        {
            var pagos = await _unitOfWork.PagoRepository.GetTotalRecaudadoSegunMetodoAsync();

            return pagos;
        }

        public async Task<IEnumerable<HistorialPagoPorEstudiante>> GetHistorialPagoPorEstudianteAsync()
        {
            var pagos = await _unitOfWork.PagoRepository.GetHistorialPagoPorEstudianteAsync();

            return pagos;
        }
    }
}
