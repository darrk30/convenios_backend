
using System.Text;

namespace wsConvenios.AuthMiddleware
{
    public class BasicAuthMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly string _realm;

        public BasicAuthMiddleware(RequestDelegate next, string realm = null)
        {
            _next = next;
            _realm = realm ?? "My Swagger Realm";
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (context.Request.Path.StartsWithSegments("/swagger"))
            {
                string authHeader = context.Request.Headers["Authorization"];
                if (authHeader != null && authHeader.StartsWith("Basic "))
                {
                    var token = authHeader.Substring("Basic ".Length).Trim();
                    var credentialString = Encoding.UTF8.GetString(Convert.FromBase64String(token));
                    var credentials = credentialString.Split(':');

                    string username = credentials[0];
                    string password = credentials[1];

                    // Verifica las credenciales
                    if (IsAuthorized(username, password))
                    {
                        await _next(context);
                        return;
                    }
                }

                // Si no está autorizado, regresa el código 401
                context.Response.Headers["WWW-Authenticate"] = $"Basic realm=\"{_realm}\"";
                context.Response.StatusCode = 401;
                return;
            }

            await _next(context);
        }

        public bool IsAuthorized(string username, string password)
        {
            // Configura tu usuario y clave aquí
            return username == "admin" && password == "password";
        }
    }
}