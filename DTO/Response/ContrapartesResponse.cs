using DTO.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.Response
{
    public class ContrapartesResponse
    {
        public List<ContraparteResponse> contrapartes { get; set; }
        public List<CoordinadorExternoResponse> coordinadores { get; set; }
    }
}
