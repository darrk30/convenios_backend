using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.Response
{
    public class CoordinadorExternoResponse
    {
        public int institucionId { get; set; }
        public string? nombre { get; set; }
        public string? cargo { get; set; }
        public int tipoCoordinadorExternoId { get; set; }
        public string? correo { get; set; }
    }
}
