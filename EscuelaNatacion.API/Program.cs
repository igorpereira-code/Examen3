using EscuelaNatacion.Core.Interfaces;
using EscuelaNatacion.Core.Services;
using EscuelaNatacion.Infrastructure.Data;
using EscuelaNatacion.Infrastructure.Filters;
using EscuelaNatacion.Infrastructure.Mappings;
using EscuelaNatacion.Infrastructure.Repositories;
using EscuelaNatacion.Infrastructure.Validators;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace EscuelaNatacion.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region Configurar la BD SqlServer
            var connectionString = builder.Configuration.GetConnectionString("ConnectionSqlServer");
            builder.Services.AddDbContext<TaskManagerContext>(options => options.UseSqlServer(connectionString));
            #endregion

            builder.Services.AddAutoMapper(typeof(MappingProfile));

            // Inyectar las dependencias
            builder.Services.AddTransient<ICursoRepository, CursoRepository>();
            builder.Services.AddTransient<ICursoService, CursoService>();
            builder.Services.AddTransient<IEstudianteRepository, EstudianteRepository>();
            builder.Services.AddTransient<IEstudianteService, EstudianteService>();
            builder.Services.AddTransient<INotificacionRepository, NotificacionRepository>();
            builder.Services.AddTransient<INotificacionService, NotificacionService>();
            builder.Services.AddTransient<IPagoRepository, PagoRepository>();
            builder.Services.AddTransient<IPagoService, PagoService>();

            // Add services to the container.
            builder.Services.AddControllers().AddNewtonsoftJson(options =>
            {
                options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
            }).ConfigureApiBehaviorOptions(options =>
            {
                options.SuppressModelStateInvalidFilter = true;
            });

            //Validaciones
            builder.Services.AddControllers(options =>
            {
                options.Filters.Add<ValidationFilter>();
            });

            // FluentValidation
            builder.Services.AddValidatorsFromAssemblyContaining<CursoDtoValidator>();
            builder.Services.AddValidatorsFromAssemblyContaining<EstudianteDtoValidator>();
            builder.Services.AddValidatorsFromAssemblyContaining<PagoDtoValidator>();
            builder.Services.AddValidatorsFromAssemblyContaining<NotificacionDtoValidator>();

            // Services
            builder.Services.AddScoped<IValidationService, ValidationService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
