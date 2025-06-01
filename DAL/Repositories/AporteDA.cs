using DAL.Contexts;
using DAL.Interfaces;

using Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories
{
    public class AporteDA: IAporteDA
    {
        public async Task<AporteBE> guardar(AcuerdosContext acuerdosContext, AporteBE aporte)
        {
            await acuerdosContext.aporte.AddAsync(aporte);
            await acuerdosContext.SaveChangesAsync();
            return aporte;
        }
        public async Task eliminarAportesByAcuerdoId(AcuerdosContext acuerdosContext, int acuerdoId)
        {
            var aportes = from integrante_X_Acuerdo in acuerdosContext.integrante_X_Acuerdo
                          join aporte in acuerdosContext.aporte
                          on integrante_X_Acuerdo.id equals aporte.integranteXAcuerdoId
                          where integrante_X_Acuerdo.acuerdoId == acuerdoId
                          select aporte;

            acuerdosContext.RemoveRange(aportes);
            await acuerdosContext.SaveChangesAsync();
        }

        public async Task<List<AporteBE>> getAportesByAcuerdoId(AcuerdosContext acuerdosContext, int acuerdoId)
        {
            var aportes = from integrante_X_Acuerdo in acuerdosContext.integrante_X_Acuerdo
                          join aporte in acuerdosContext.aporte
                          on integrante_X_Acuerdo.id equals aporte.integranteXAcuerdoId
                          where integrante_X_Acuerdo.acuerdoId == acuerdoId
                          select aporte;

            return await aportes.ToListAsync();
        }
    }
}
