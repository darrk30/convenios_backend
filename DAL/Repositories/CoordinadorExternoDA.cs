using DAL.Contexts;
using DAL.Interfaces;

using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories
{
    public class CoordinadorExternoDA: ICoordinadorExternoDA
    {
        public async Task<CoordinadorExternoBE> guardar(AcuerdosContext acuerdosContext, CoordinadorExternoBE coordinadorExterno)
        {
            await acuerdosContext.coordinadorExterno.AddAsync(coordinadorExterno);
            await acuerdosContext.SaveChangesAsync();
            return coordinadorExterno;
        }
        public async Task<List<CoordinadorExternoBE>> guardar(AcuerdosContext acuerdosContext, List<CoordinadorExternoBE> coordinadoresExternos)
        {
            await acuerdosContext.coordinadorExterno.AddRangeAsync(coordinadoresExternos);
            await acuerdosContext.SaveChangesAsync();
            return coordinadoresExternos;
        }
        public async Task eliminarCoordinadoresExternosByAcuerdoId(AcuerdosContext acuerdosContext, int acuerdoId)
        {
            var coordinadores = from integrante_X_Acuerdo in acuerdosContext.integrante_X_Acuerdo
                                join coordinador in acuerdosContext.coordinadorExterno
                                on integrante_X_Acuerdo.id equals coordinador.integrante_X_acuerdoId
                                where integrante_X_Acuerdo.acuerdoId == acuerdoId
                                select coordinador;

            acuerdosContext.RemoveRange(coordinadores);
            await acuerdosContext.SaveChangesAsync();
        }
    }
}
