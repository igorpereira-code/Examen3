using EscuelaNatacion.Core.Interfaces;
using EscuelaNatacion.Core.Services;
using EscuelaNatacion.Infrastructure.Data;
using EscuelaNatacion.Infrastructure.Filters;
using EscuelaNatacion.Infrastructure.Mappings;
using EscuelaNatacion.Infrastructure.Repositories;
using EscuelaNatacion.Infrastructure.Validators;
using FluentValidation;
using Microsoft.AspNetCore.Connections;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.EntityFrameworkCore;

namespace EscuelaNatacion.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            //Configurar los secretos de usuario
            if (builder.Environment.IsDevelopment())
            {
                builder.Configuration.AddUserSecrets<Program>();
            }

            #region Configurar la BD SqlServer
            var connectionString = builder.Configuration.GetConnectionString("ConnectionSqlServer");
            builder.Services.AddDbContext<TaskManagerContext>(options => options.UseSqlServer(connectionString));
            #endregion

            #region Configurar la BD MySql
            //var connectionString = builder.Configuration.GetConnectionString("ConnectionMySql");
            //builder.Services.AddDbContext<SocialMediaContext>(options =>
            //  options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));
            #endregion

            builder.Services.AddAutoMapper(typeof(MappingProfile));

            // Inyectar las dependencias
           // builder.Services.AddTransient<ICursoRepository, CursoRepository>();
            builder.Services.AddTransient<ICursoService, CursoService>();
            //builder.Services.AddTransient<IEstudianteRepository, EstudianteRepository>();
            builder.Services.AddTransient<IEstudianteService, EstudianteService>();
            //builder.Services.AddTransient<INotificacionRepository, NotificacionRepository>();
            builder.Services.AddTransient<INotificacionService, NotificacionService>();
            //builder.Services.AddTransient<IPagoRepository, PagoRepository>();
            builder.Services.AddTransient<IPagoService, PagoService>();
            builder.Services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
            builder.Services.AddTransient<IUnitOfWork, UnitOfWork>();
            builder.Services.AddSingleton<IDbConnectionFactory, DbConnectionFactory>();
            builder.Services.AddScoped<IDapperContext, DapperContext>();

            // Add services to the container.
            builder.Services.AddControllers(options =>
            {
                options.Filters.Add<GlobalExceptionFilter>();
            }).AddNewtonsoftJson(options =>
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


            //Configuracion de Swagger para generar documentacion
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new()
                {
                    Title = "Backend Escuela Natacion Api",
                    Version = "v1",
                    Description = "Documentacion de la API de escuela Natacion .NET 9",
                    Contact = new()
                    {
                        Name = "Igor Pereira Rosado",
                        Email = "igor.pereira@ucb.edu.bo"
                    }
                });

                var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                options.IncludeXmlComments(xmlPath);
                options.EnableAnnotations();
            });

            builder.Services.AddApiVersioning(options =>
            {
                // Reporta las versiones soportadas y obsoletas en encabezados de respuesta
                options.ReportApiVersions = true;

                // Versión por defecto si no se especifica
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.DefaultApiVersion = new ApiVersion(1, 0);

                // Soporta versionado mediante URL, Header o QueryString
                options.ApiVersionReader = ApiVersionReader.Combine(
                    new UrlSegmentApiVersionReader(),       // Ejemplo: /api/v1/...
                    new HeaderApiVersionReader("x-api-version"), // Ejemplo: Header → x-api-version: 1.0
                    new QueryStringApiVersionReader("api-version") // Ejemplo: ?api-version=1.0
                );
            });

            // FluentValidation
            builder.Services.AddValidatorsFromAssemblyContaining<CursoDtoValidator>();
            builder.Services.AddValidatorsFromAssemblyContaining<EstudianteDtoValidator>();
            builder.Services.AddValidatorsFromAssemblyContaining<PagoDtoValidator>();
            builder.Services.AddValidatorsFromAssemblyContaining<NotificacionDtoValidator>();

            // Services
            builder.Services.AddScoped<IValidationService, ValidationService>();

            var app = builder.Build();

            //Usar swagger
            if (app.Environment.IsDevelopment())
            {
                //LocalHoat = tiwmpo de desarrollo
                app.UseSwagger();
                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("swagger/v1/swagger.json", "Blackend Escuela Natacion API version 1"); //Hace lo de descgargar el json de la url
                    options.RoutePrefix = string.Empty;
                });
            }

            // Configure the HTTP request pipeline.

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
