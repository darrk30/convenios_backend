using DTO.Request;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.Request
{
    public class DatosITPRequest
    {
        public int ejecutorItp {  get; set; }
        public decimal aporteMonetario { get; set; }
        public decimal aporteNoMonetario { get; set; }
        
        public List<ProponenteRequest> proponentes { get; set; }
    }
}
