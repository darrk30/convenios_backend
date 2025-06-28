

namespace wsConvenios.Models
{
public class CorreoConfiguracion
    {
        public string SmtpHost { get; set; } = null!;
        public int SmtpPort { get; set; }
        public bool EnableSsl { get; set; }
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string FromName { get; set; } = null!;
        public string FromAddress { get; set; } = null!;
    }
}