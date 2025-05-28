using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.Response
{
    public class OficinaOUnidadOrganicaResponse
    {
        public int id { get; set; }
        public required string nombre { get; set; }
        public required string siglas { get; set; }
    }
}
