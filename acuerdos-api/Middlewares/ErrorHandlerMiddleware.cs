using DTO;
using System.Net.Mail;
using System.Net;
using System.Text.Json;
using SimpleImpersonation;
using DTO.Exceptions;
using BL.Exceptions;

namespace acuerdos_api.Middlewares
{
    public class ErrorHandlerMiddleware
    {
        private readonly RequestDelegate _next;

        public ErrorHandlerMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context, ILogger<Startup> logger)
        {
            try
            {
                await _next(context);
            }
            catch (Exception error) //when (error is ApplicationException || error is SystemException)
            {
                var response = context.Response;
                response.ContentType = "application/json";
                var responseModel = new ResponseDto<int> { success = false, message = error.Message };
                switch (error)
                {
                    case SmtpException e:
                        response.StatusCode = (int)HttpStatusCode.Conflict;
                        break;
                    case ApiException e:
                        // custom application error
                        response.StatusCode = (int)HttpStatusCode.BadRequest;
                        break;

                    case KeyNotFoundException e:
                        // not found error
                        response.StatusCode = (int)HttpStatusCode.NotFound;
                        break;
                    case EntidadBuscadaNoExisteException e:
                        response.StatusCode = (int)HttpStatusCode.NotFound;
                        break;
                    case ImpersonationException e:
                        // not found error
                        response.StatusCode = (int)HttpStatusCode.NotFound;
                        break;
                    case EntidadBuscadaYaExisteException e:
                        response.StatusCode = (int)HttpStatusCode.Conflict;
                        break;
                    default:
                        // unhandled error
                        response.StatusCode = (int)HttpStatusCode.NotFound;
                        break;
                }
                var msnError = error.Message + "\n" + (error.InnerException != null ? error.InnerException.Message : "") + "\n";// + error.StackTrace;
                logger.LogError($"Error inesperado: {msnError}");
                responseModel.message = msnError;
                var result = JsonSerializer.Serialize(responseModel);
                await response.WriteAsync(result);
            }
        }
    }
}
