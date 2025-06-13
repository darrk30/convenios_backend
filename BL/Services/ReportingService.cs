using Microsoft.Extensions.Configuration;
using System.Net;
using System.Web;
using System.Globalization;
using BL.Interfaces;
using Microsoft.SqlServer.Server;
using Microsoft.AspNetCore.WebUtilities;

namespace BL.Services
{
    public class ReportingService: IReportingService
    {
        private IConfiguration _configuration;
        public ReportingService(IConfiguration configuration)
        {
            //var configurationBuilder = new ConfigurationBuilder();
            //var path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
            //configurationBuilder.AddJsonFile(path, false);
            _configuration = configuration;
        }
        public async Task<byte[]> GenerarReporteListaConvenios(DateTime? fechaInicioToLookFor, DateTime? fechaFinToLookFor, int? estadoAcuerdoId, int? modalidadConvenioId, int? integranteId, int? paisId, int? tipoInstitucionId, int? sectorPublicPrivadoId)
        {
            var baseURL = new Uri(_configuration.GetSection("AppSettings:SSRS:ReportServerUrl").Get<string>());

            var culture = CultureInfo.GetCultureInfo("en-US");
            var fechaInicioToLookForEncoded = HttpUtility.UrlEncode(fechaInicioToLookFor.ToString());
            var fechaFinToLookForEncoded = HttpUtility.UrlEncode(fechaFinToLookFor.ToString());

            //var urlParams = $"&fechaInicioToLookFor={fechaInicioToLookForEncoded}&fechaFinToLookFor={fechaFinToLookForEncoded}&estadoAcuerdoId={estadoAcuerdoId}&modalidadConvenioId={modalidadConvenioId}&integranteId={integranteId}&paisId={paisId}&tipoInstitucionId={tipoInstitucionId}&sectorPublicPrivadoId={sectorPublicPrivadoId}";
            var param = new Dictionary<string, string>() {
                { "fechaInicioToLookFor", fechaInicioToLookFor.ToString() },
                { "fechaFinToLookFor", fechaFinToLookFor.ToString() },
                { "estadoAcuerdoId", estadoAcuerdoId.ToString() },
                { "modalidadConvenioId", modalidadConvenioId.ToString() },
                { "integranteId", integranteId.ToString() },
                { "paisId", paisId.ToString() },
                { "tipoInstitucionId", tipoInstitucionId.ToString() },
                { "sectorPublicPrivadoId", sectorPublicPrivadoId.ToString() },
                { "rs:Format", "EXCELOPENXML" }
            };


            var reportViewerUrl = new Uri(baseURL, "Pages/ReportViewer.aspx?%2fListaConveniosReport");
            var query = "";
            foreach(var item in param)
            {
                if (!item.Value.Equals(""))
                {
                    query += $"&{item.Key}={HttpUtility.UrlEncode(item.Value)}";
                }
            }

            var url = new Uri($"{reportViewerUrl.ToString()}{query}");
            string? username = _configuration.GetSection("AppSettings:SSRS_Username").Get<string>();
            string? password = _configuration.GetSection("AppSettings:SSRS_Password").Get<string>();
            
            HttpClientHandler handler = new()
            {
                Credentials = new NetworkCredential(username, password)
            };

            HttpClient client = new(handler);

            using HttpResponseMessage response = await client.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsByteArrayAsync();
            }
            else
            {
                throw new Exception("Failed to render report with the status code: " + response.StatusCode);
            }
        }
    }
}
