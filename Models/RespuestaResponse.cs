namespace wsConvenios.Models
{   
    //[NotMapped]
    public class RespuestaResponse
    {

        public Boolean? exitoso { get; set;}
        public int? respuesta { get; set; }

        public string? mensaje { get; set; }

        public object? dato  { get; set; }

        public object? datos  { get; set; }
        public object? total  { get; set; }
       
    }
}
