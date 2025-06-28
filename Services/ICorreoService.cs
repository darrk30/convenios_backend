using System.Collections.Generic;
using wsConvenios.Entitys;

//using wsConvenios.Models.Request;
using wsConvenios.Models;
namespace wsConvenios.Services
{
    public interface ICorreoService
    {
        Task EnviarCorreoAsync(string to, string subject, string htmlBody);
    }
}
