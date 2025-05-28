using Microsoft.AspNetCore.Http;
using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using UAParser;
using Microsoft.Extensions.Configuration;

namespace Util
{
    public class Helper
    {
        public static string GetIpCliente(HttpResponse Response)
        {
            string ip = Response.HttpContext.Connection.RemoteIpAddress.ToString();
            try
            {
                if (ip == "::1")
                {
                    ip = Dns.GetHostAddresses(Dns.GetHostName())[3].ToString();
                }
            }
            catch (Exception e)
            {
                ip = "::1";
            }
            return ip;
        }

        public static string GetNavegadorCliente(HttpRequest Request)
        {
            var userAgent = Request.Headers["User-Agent"];
            var uaParser = Parser.GetDefault();
            ClientInfo c = uaParser.Parse(userAgent);
            string browser = c.ToString();
            return browser;
        }

        public static string GetUrlIntranet()
        {
            var configurationBuilder = new ConfigurationBuilder();
            var path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
            configurationBuilder.AddJsonFile(path, false);

            var root = configurationBuilder.Build();
            string data = root.GetSection("AppSettings").GetSection("url_intranet").Value;
            return data;
        }

        public static string ReExtension(string fileExtension)
        {
            string archivo = fileExtension.ToUpper();
            switch (archivo)
            {
                case ".TIF":
                    return "image/tiff";
                case ".GIF":
                    return "image/gif";
                case ".JPG":
                    return "image/jpeg";
                case ".PNG":
                    return "image/png";
                case ".PDF":
                    return "application/pdf";
                case ".DOC":
                    return "application/msword";
                case ".DOCX":
                    return "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                case ".XLS":
                    return "application/vnd.ms-excel";
                case ".XLSX":
                    return "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            }
            string nuevaext = Right(archivo, archivo.Length - 1);
            return "application/" + nuevaext;
        }

        public static string Right(string str, int length)
        {
            return str.Substring(str.Length - length, length);
        }

        public static int CalcularEdadActual(DateTime? Fecha_Nacimiento)
        {
            var fecha_actual = DateTime.Today;
            var fecha_nac = (DateTime)Fecha_Nacimiento;

            int edad_actual = fecha_actual.Year - fecha_nac.Year;
            if (fecha_actual < fecha_nac.AddYears(edad_actual))
            {
                edad_actual--;
            }
            return edad_actual;
        }

        public static string Capitalize(string cadena)
        {
            if (string.IsNullOrEmpty(cadena))
            {
                return null;
            }
            cadena = cadena.ToLower();
            cadena = (CultureInfo.InvariantCulture.TextInfo.ToTitleCase(cadena));
            return cadena;
        }

        public static bool validar_letras(string psw)
        {
            int cont_l = Regex.Matches(psw, @"[a-zA-Z]").Count;

            if (cont_l > 0)
            {
                return true;
            }
            return false;
        }

        public static bool validar_numeros(string psw)
        {
            int cont_n = Regex.Matches(psw, @"[0-9]").Count;

            if (cont_n > 0)
            {
                return true;
            }
            return false;
        }

        public static bool validar_caracteres_especiales(string psw)
        {
            string[] lista_ec = new string[] { "*", "@", "#", "$", "%", "&", "(", ")", ".", "-", "_" };

            foreach (var item in lista_ec)
            {
                if (psw.Contains(item))
                {
                    return true;
                }
            }
            return false;
        }
        public static string GetNombreMes(int mes)
        {
            string str = string.Empty;
            switch (mes)
            {
                case 1: str = "Enero"; break;
                case 2: str = "Febrero"; break;
                case 3: str = "Marzo"; break;
                case 4: str = "Abril"; break;
                case 5: str = "Mayo"; break;
                case 6: str = "Junio"; break;
                case 7: str = "Julio"; break;
                case 8: str = "Agosto"; break;
                case 9: str = "Septiembre"; break;
                case 10: str = "Octubre"; break;
                case 11: str = "Noviembre"; break;
                case 12: str = "Diciembre"; break;
                default:
                    break;
            }
            return str;
        }

        public static bool ValidarCorreo(string email)
        {
            bool res = Regex.IsMatch(email, @"\A(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?)\Z", RegexOptions.IgnoreCase);
            return res;
        }

        public static DateTime getFirstDateTimeOfYear(int year)
        {
            DateTime date = DateTime.Today;
            return date.AddYears(year - date.Year).AddMonths(1 - date.Month).AddDays(1 - date.Day);
        }
        public static DateTime getLastDateTimeOfYear(int year)
        {
            return getFirstDateTimeOfYear(year + 1).AddMicroseconds(-1);
        }
    }
}
