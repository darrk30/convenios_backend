using System.Reflection;
using System.Text;
using AutoMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using wsConvenios.AuthMiddleware;
using wsConvenios.Context;
using wsConvenios.Repositories;
using wsConvenios.Services;
using wsConvenios.Models.DTOs;

using OpenTelemetry;
using OpenTelemetry.Trace;
using OpenTelemetry.Instrumentation.AspNetCore;
using OpenTelemetry.Instrumentation.Http;
using OpenTelemetry.Resources;
using OpenTelemetry.Metrics;
using OpenTelemetry.Logs;
using wsConvenios.Models;
using Microsoft.AspNetCore.Authentication;
using wsConvenios.Help.Keycloak;


var builder = WebApplication.CreateBuilder(args);
ConfigurationManager configuration = builder.Configuration;

var securityKey = configuration["Authentication:JwtBearer:SecurityKey"];
var urlAceptadas = builder.Configuration["AllowedHosts"].ToString().Split(",");

builder.Services
    .AddHttpContextAccessor()
    .AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        //options.Authority = "https://sso-dev.itp.gob.pe:8080/realms/itp";
        options.Authority = builder.Configuration["Sso:Url"];  //"https://sso-dev.itp.gob.pe:8080/realms/itp";
        options.RequireHttpsMetadata = Convert.ToBoolean(builder.Configuration["Sso:RequireHttpsMetadata"]); 
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateAudience = false // ← ESTO PERMITE 'aud' diferente
        };
    });

builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromSeconds(10);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
/*Configuracion AutoMapper */

var mapperConfig = new MapperConfiguration(mc =>
{
    mc.AddProfile(new MappingProfile());
});

IMapper mapper = mapperConfig.CreateMapper();
builder.Services.AddSingleton(mapper);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
   options.UseSqlServer(
    //Environment.GetEnvironmentVariable("DefaultConnectionITPSISCONVENIOS")
    builder.Configuration.GetConnectionString("DefaultConnectionITPSISCONVENIOS"), 
    sqlServerOptions => sqlServerOptions.CommandTimeout(120).UseCompatibilityLevel(120)
   )
);

builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource.AddService("wsConvenios.Api"))
    .WithMetrics(metrics =>
    {
        metrics
            .AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation();
        //.AddConsoleExporter();
        //metrics.AddOtlpExporter(options => options.Endpoint = new Uri("http://localhost:18889"));
        metrics.AddOtlpExporter(options => {
            options.Endpoint = new Uri("http://localhost:4317");
            //options.Protocol = OpenTelemetry.Exporter.OtlpExportProtocol.Grpc;
        });
    })
    .WithTracing(tracing =>
    {
        tracing
            .AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation()
            .AddEntityFrameworkCoreInstrumentation();
        //tracing.AddOtlpExporter(options => options.Endpoint = new Uri("http://localhost:18889"));
        tracing.AddOtlpExporter(options => {
            options.Endpoint = new Uri("http://localhost:4317");
            //options.Protocol = OpenTelemetry.Exporter.OtlpExportProtocol.Grpc;
        });
    });

builder.Logging.AddOpenTelemetry(logging => {
    logging.AddConsoleExporter()
        .SetResourceBuilder(ResourceBuilder.CreateDefault().AddService("wsConvenios.Api"));
    //logging.AddOtlpExporter(options => options.Endpoint = new Uri("http://localhost:18889"));
    logging.AddOtlpExporter(options => {
        options.Endpoint = new Uri("http://localhost:4317");
        //options.Protocol = OpenTelemetry.Exporter.OtlpExportProtocol.Grpc;
    });
});

builder.Services.AddTransient<IClaimsTransformation, ClaimsTransformationService>();

builder.Services.AddScoped<IConvenioRepository, ConvenioRepository>();
builder.Services.AddScoped<IConvenioService, ConvenioService>();

builder.Services.AddScoped<IModalidadConvenioRepository, ModalidadConvenioRepository>();
builder.Services.AddScoped<IModalidadConvenioService, ModalidadConvenioService>();

builder.Services.AddScoped<IOficinaRepository, OficinaRepository>();
builder.Services.AddScoped<IOficinaService, OficinaService>();

builder.Services.AddScoped<IPersonaRepository, PersonaRepository>();
builder.Services.AddScoped<IPersonaService, PersonaService>();

builder.Services.AddScoped<ITipoDocumentoRepository, TipoDocumentoRepository>();
builder.Services.AddScoped<ITipoDocumentoService, TipoDocumentoService>();

builder.Services.AddScoped<IArchivoRepository, ArchivoRepository>();
builder.Services.AddScoped<IArchivoService, ArchivoService>();

builder.Services.AddScoped<IResultadoRepository, ResultadoRepository>();
builder.Services.AddScoped<IResultadoService, ResultadoService>();

builder.Services.AddScoped<IContraparteRepository, ContraparteRepository>();
builder.Services.AddScoped<IContraparteService, ContraparteService>();

builder.Services.AddScoped<IInstitucionRepository, InstitucionRepository>();
builder.Services.AddScoped<IInstitucionService, InstitucionService>();

builder.Services.AddScoped<IContraparteCoordinadorRepository, ContraparteCoordinadorRepository>();
builder.Services.AddScoped<IContraparteCoordinadorService, ContraparteCoordinadorService>();

builder.Services.AddScoped<ITipoCoordinadorRepository, TipoCoordinadorRepository>();
builder.Services.AddScoped<ITipoCoordinadorService, TipoCoordinadorService>();

builder.Services.AddScoped<ITipoInstitucionRepository, TipoInstitucionRepository>();
builder.Services.AddScoped<ITipoInstitucionService, TipoInstitucionService>();

builder.Services.AddScoped<ISectorInstitucionRepository, SectorInstitucionRepository>();
builder.Services.AddScoped<ISectorInstitucionService, SectorInstitucionService>();

builder.Services.AddScoped<IEstadoConvenioRepository, EstadoConvenioRepository>();
builder.Services.AddScoped<IEstadoConvenioService, EstadoConvenioService>();

builder.Services.AddScoped<IPaisRepository, PaisRepository>();
builder.Services.AddScoped<IPaisService, PaisService>();

builder.Services.AddScoped<IEvaluacionAnualRepository, EvaluacionAnualRepository>();
builder.Services.AddScoped<IEvaluacionAnualService, EvaluacionAnualService>();

builder.Services.AddScoped<IEvaluacionAnualPlanTrabajoRepository, EvaluacionAnualPlanTrabajoRepository>();
builder.Services.AddScoped<IEvaluacionAnualPlanTrabajoService, EvaluacionAnualPlanTrabajoService>();

builder.Services.AddScoped<IOficinaProponenteRepository, OficinaProponenteRepository>();
builder.Services.AddScoped<IOficinaProponenteService, OficinaProponenteService>();

builder.Services.AddScoped<IReporteRepository, ReporteRepository>();
builder.Services.AddScoped<IReporteService, ReporteService>();

builder.Services.AddScoped<IExpedienteRepository, ExpedienteRepository>();
builder.Services.AddScoped<IExpedienteService, ExpedienteService>();

builder.Services.AddScoped<ITipoConvenioRepository, TipoConvenioRepository>();
builder.Services.AddScoped<ITipoConvenioService, TipoConvenioService>();
builder.Services.AddScoped<INotificacionRepository, NotificacionRepository>();

builder.Services.AddScoped<IEtapaEnGestionService, EtapaEnGestionService>();
builder.Services.AddScoped<IEtapaEnGestionRepository, EtapaEnGestionRepository>();
builder.Services.AddScoped<IActividadEnGestionService, ActividadEnGestionService>();
builder.Services.AddScoped<IActividadEnGestionRepository, ActividadEnGestionRepository>();

builder.Services.AddScoped<IUserPrincipalService, UserPrincipalService>();

builder.Services.AddSingleton<IKeycloakTokenProvider, KeycloakTokenProvider>();
builder.Services.AddScoped<IKeycloakUserRepository, KeycloakUserRepository>();

builder.Services.Configure<CorreoConfiguracion>(
    builder.Configuration.GetSection("EmailSettings"));
builder.Services.AddTransient<ICorreoService, CorreoService>();
//builder.Services.AddControllers();
builder.Services.AddControllers(opt =>
{
    var policy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
    opt.Filters.Add(new AuthorizeFilter(policy));
}); //con JWT


//builder.Services.AddHttpClient();

var myAngularPolicy = "myAngularPolicy";
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: myAngularPolicy,builder => {
        builder.WithOrigins(urlAceptadas).AllowAnyMethod().AllowAnyHeader();
    });
});

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(opt =>
{
    opt.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "ITP - SISCONVENIOS",
        Description = "Sistema de Convenios (CONVENIOS)",
        TermsOfService = new Uri("https://example.com/terms"),
        Contact = new OpenApiContact
        {
            Name = "ITP Contactos",
            Url = new Uri("https://example.com/contact")
        },
        License = new OpenApiLicense
        {
            Name = "Licencia",
            Url = new Uri("https://example.com/license")
        }
    });

    opt.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Ingrese 'Bearer' [espacio] y luego su token JWT",
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        BearerFormat = "JWT",
        Scheme = "Bearer"
    });

    opt.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type=ReferenceType.SecurityScheme,
                    Id="Bearer"
                }
            },
            new string[]{}
        }
    });

    // using System.Reflection;
    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    opt.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));
});


builder.Services.AddHttpClient();

var app = builder.Build();

// Configure the HTTP request pipeline.
//app.UseMiddleware<BasicAuthMiddleware>();
// if (app.Environment.IsDevelopment())
// {
    app.UseSwagger();
    app.UseSwaggerUI();
//}

app.UseHttpsRedirection();
app.UseRouting();
app.UseCors(myAngularPolicy);
app.UseAuthentication(); 
app.UseAuthorization();
app.UseSession();
app.MapControllers();


app.Run();