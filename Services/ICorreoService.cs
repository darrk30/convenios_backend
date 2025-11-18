using System.Collections.Generic;
using wsConvenios.Entities;

//using wsConvenios.Models.Request;
using wsConvenios.Models;
namespace wsConvenios.Services
{
    public interface ICorreoService
    {
        Task EnviarCorreoAsync(string to, string subject, string htmlBody);
    }
}
