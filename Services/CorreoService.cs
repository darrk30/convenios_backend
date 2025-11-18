
using AutoMapper;
using wsConvenios.Entities;
using wsConvenios.Models;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using wsConvenios.Repositories;
using Microsoft.Extensions.Options;
using System.Net.Mail;
using System.Net;


namespace wsConvenios.Services
{
    public class CorreoService : ICorreoService
    {
        private readonly CorreoConfiguracion _settings;
        public CorreoService(
            IOptions<CorreoConfiguracion> options
        )
        {
            _settings = options.Value;
        }

        public async Task EnviarCorreoAsync(string to, string subject, string htmlBody)
        {
            using var client = new SmtpClient(_settings.SmtpHost, _settings.SmtpPort)
            {
                Credentials = new NetworkCredential(_settings.Username, _settings.Password),
                EnableSsl = _settings.EnableSsl
            };

            var mail = new MailMessage
            {
                From = new MailAddress(_settings.FromAddress, _settings.FromName),
                Subject = subject,
                Body = htmlBody,
                IsBodyHtml = true
            };
            mail.To.Add(to);

            await client.SendMailAsync(mail);
        }
    }
}