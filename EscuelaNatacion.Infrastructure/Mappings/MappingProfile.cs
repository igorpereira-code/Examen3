using AutoMapper;
using EscuelaNatacion.Core.CustomEntities;
using EscuelaNatacion.Infrastructure.Data;
using EscuelaNatacion.Infrastructure.DTOs;
namespace EscuelaNatacion.Infrastructure.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile() 
        {
            CreateMap<Curso, CursoDto>();
            CreateMap<CursoDto, Curso>();
            CreateMap<Pago, PagoDto>();
            CreateMap<PagoDto, Pago>().ForMember(dest => dest.IdEstudianteNavigation, opt => opt.Ignore());
            CreateMap<Notificacion, NotificacionDto>();
            CreateMap<NotificacionDto, Notificacion>();
            CreateMap<Estudiante, EstudianteDto>();
            CreateMap<EstudianteDto, Estudiante>();
            CreateMap<CursoConEstudiantes, Curso>();
            CreateMap<Curso, CursoConEstudiantes>();

        }
    }
}
