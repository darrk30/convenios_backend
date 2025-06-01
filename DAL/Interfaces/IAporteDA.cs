using DAL.Contexts;
using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IAporteDA
    {
        Task<AporteBE> guardar(AcuerdosContext acuerdosContext, AporteBE aporte);
        Task eliminarAportesByAcuerdoId(AcuerdosContext acuerdosContext, int acuerdoId);
        Task<List<AporteBE>> getAportesByAcuerdoId(AcuerdosContext acuerdosContext, int acuerdoId);
    }
}
