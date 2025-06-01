using DAL.Contexts;
using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface ICoordinadorExternoDA
    {
        Task<CoordinadorExternoBE> guardar(AcuerdosContext acuerdosContext, CoordinadorExternoBE coordinadorExterno);
        Task<List<CoordinadorExternoBE>> guardar(AcuerdosContext acuerdosContext, List<CoordinadorExternoBE> coordinadoresExternos);
        Task eliminarCoordinadoresExternosByAcuerdoId(AcuerdosContext acuerdosContext, int acuerdoId);
    }
}
