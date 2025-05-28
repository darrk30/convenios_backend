using Microsoft.OpenApi.Models;
using System.Text;
using acuerdos_api.Middlewares;
using Microsoft.EntityFrameworkCore;
using DAL.Contexts;
using Util;
using BL.Interfaces;
using BL.Services;
using DAL.Interfaces;
using DAL.Repositories;
using System.Reflection;
using Entities;

namespace acuerdos_api
{
    public class Startup
    {
        //public const string FRONTEND_CORS = Configuration["Intranet_cors"].ToString().Split(","); //"Intranet_cors";
        public const string myAngularPolicy = "AllowAllOrigins";
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            //Generar la semilla
            //var semilla = "InstitutoTecnologicoMogtaITPAC2025";
            //var semillarByte = Encoding.UTF8.GetBytes(semilla);
            //var key = new SymmetricSecurityKey(semillarByte);

            services.AddTransient<IModalidadConvenioService, ModalidadConvenioService>();
            services.AddTransient<IModalidadConvenioDA, ModalidadConvenioDA>();
            services.AddTransient<IOficinaOUnidadOrganicaService, OficinaOUnidadOrganicaService>();
            services.AddTransient<IOficinaOUnidadOrganicaDA, OficinaOUnidadOrganicaDA>();

            services.AddTransient<IEstadoAcuerdoService, EstadoAcuerdoService>();
            services.AddTransient<IEstadoAcuerdoDA, EstadoAcuerdoDA>();

            services.AddTransient<IConvenioService, ConvenioService>();
            services.AddTransient<IAcuerdoService, AcuerdoService>();
            services.AddTransient<IAcuerdoDA, AcuerdoDA>();


            services.AddTransient<IInstitucionService, InstitucionService>();
            services.AddTransient<IInstitucionDA, InstitucionDA>();

            services.AddTransient<IPaisService, PaisService>();
            services.AddTransient<IPaisDA, PaisDA>();
            services.AddTransient<ISectorPublicoPrivadoService, SectorPublicoPrivadoService>();
            services.AddTransient<ISectorPublicoPrivadoDA, SectorPublicoPrivadoDA>();
            services.AddTransient<ITipoInstitucionService, TipoInstitucionService>();
            services.AddTransient<ITipoInstitucionDA, TipoInstitucionDA>();
            services.AddTransient<ITipoCoordinadorExternoService, TipoCoordinadorExternoService>();
            services.AddTransient<ITipoCoordinadorExternoDA, TipoCoordinadorExternoDA>();

            services.AddTransient<IPersonaService, PersonaService>();
            services.AddTransient<IPersonaDA, PersonaDA>();

            services.AddTransient<IProponenteDA, ProponenteDA>();
            services.AddTransient<ICoordinadorProponenteDA, CoordinadorProponenteDA>();

            services.AddTransient<IIntegrante_X_AcuerdoDA, Integrante_X_AcuerdoDA>();
            services.AddTransient<IAporteDA, AporteDA>();

 

        //            public DbSet<TipoIntegranteBE> tipoIntegrante { get; set; }
        //public DbSet<IntegranteBE> integrante { get; set; }
        //public DbSet<ResultadoBE> resultado { get; set; }
        //public DbSet<ActividadBE> actividad { get; set; }
        //public DbSet<Actividad_X_MesBE> actividad_X_Mes { get; set; }

        services.AddDbContext<AcuerdosContext>(options =>
            {
                options.UseSqlServer(Configuration.GetConnectionString("db_acuerdos"), sqlServerOptions => sqlServerOptions.CommandTimeout(120));
            });


            //services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            //    .AddJwtBearer(option =>
            //    {
            //        option.TokenValidationParameters = new TokenValidationParameters
            //        {
            //            IssuerSigningKey = key,
            //            ValidateLifetime = true,
            //            ValidIssuer = "www.gestiontalento.com",
            //            ValidAudience = "www.gestiontalento.com",
            //            ValidateIssuer = true
            //        };
            //    });

            //services.AddCors(options =>
            //{
            //    options.AddPolicy(name: FRONTEND_CORS, builder =>
            //    {
            //        var url = Helper.GetUrlIntranet();
            //        builder.WithOrigins(url)//
            //        .AllowAnyHeader()
            //        .AllowAnyMethod();
            //    });
            //});
            //services.AddCors(options =>
            //{
            //    options.AddPolicy(name: "AllowAllOrigins",
            //        configurePolicy: policy =>
            //        {
            //            policy.AllowAnyOrigin()
            //                .AllowAnyHeader()
            //                .AllowAnyMethod();
            //        });
            //});

            var urlsIntranet = Configuration["AppSettings:url_intranet"]?.Split(",", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            services.AddCors(options =>
            {
                options.AddPolicy(name: "AllowAllOrigins", builder => {
                    builder.WithOrigins(urlsIntranet).AllowAnyMethod().AllowAnyHeader();
                });
            });



            services.AddControllers();
            
            AddSwagger(services);
        }

        private void AddSwagger(IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();

            services.AddSwaggerGen(options =>
            {
                var groupName = "v1";
                options.SwaggerDoc(groupName, new OpenApiInfo
                {
                    Title = $"API WEB {groupName}",
                    Version = groupName,
                    Description = "Acuerdos API - ITP",
                    Contact = new OpenApiContact
                    {
                        Name = "Acuerdos API",
                        Email = string.Empty,
                        Url = new Uri("http://acuerdosapi.itp.gob.pe"),
                    }
                });
                //options.SupportNonNullableReferenceTypes();

                //options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                //{
                //    In = ParameterLocation.Header,
                //    Description = "Ingrese 'Bearer' [espacio] y luego su token JWT",
                //    Name = "Authorization",
                //    Type = SecuritySchemeType.ApiKey,
                //    BearerFormat = "JWT",
                //    Scheme = "Bearer"
                //});

                //options.AddSecurityRequirement(new OpenApiSecurityRequirement
                //{
                //    {
                //        new OpenApiSecurityScheme
                //        {
                //            Reference = new OpenApiReference
                //            {
                //                Type=ReferenceType.SecurityScheme,
                //                Id="Bearer"
                //            }
                //        },
                //        new string[]{}
                //    }
                //});

                string[] xmlFilenames = ["acuerdos-api.xml", "DTO.xml"];
                Array.ForEach(xmlFilenames, (filename) => options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, filename)));
            });
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ILogger<Startup> logger)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            app.UseMiddleware<ErrorHandlerMiddleware>();
            //app.ExceptionManager(logger);

            app.UseHttpsRedirection();

            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                string swaggerJsonBasePath = string.IsNullOrWhiteSpace(c.RoutePrefix) ? "." : "..";
                c.SwaggerEndpoint($"{swaggerJsonBasePath}/swagger/v1/swagger.json", "Acuerdos API V1");
            });


            app.UseRouting();
            app.UseCors("AllowAllOrigins");
            
            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers()
                .RequireCors("AllowAllOrigins");
            });
        }
    }
}
