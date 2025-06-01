using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.Response
{
    public class ContraparteResponse
    {
        public int institucionId { get; set; }
        public decimal aporteMonetario { get; set; }
        public decimal aporteNoMonetario { get; set; }
    }
}
