using DAL.Contexts;
using DAL.Interfaces;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class Integrante_X_AcuerdoDA: IIntegrante_X_AcuerdoDA
    {
        public async Task<List<Integrante_X_AcuerdoBE>> guardar(AcuerdosContext acuerdosContext, List<Integrante_X_AcuerdoBE> integrante_X_acuerdo)
        {
            await acuerdosContext.integrante_X_Acuerdo.AddRangeAsync(integrante_X_acuerdo);
            await acuerdosContext.SaveChangesAsync();
            return integrante_X_acuerdo;
        }

        public async Task eliminarIntegrante_X_AcuerdoByAcuerdoId(AcuerdosContext acuerdosContext, int acuerdoId)
        {
            var integrantes_X_Acuerdos = from integrante_X_acuerdo in acuerdosContext.integrante_X_Acuerdo
                                         where integrante_X_acuerdo.acuerdoId == acuerdoId
                                         select integrante_X_acuerdo;

            acuerdosContext.RemoveRange(integrantes_X_Acuerdos);
            await acuerdosContext.SaveChangesAsync();
        }

        public async Task<List<Integrante_X_AcuerdoBE>> getIntegrantesXAcuerdoByAcuerdoId(AcuerdosContext acuerdosContext, int acuerdoId)
        {
            var integrantes_X_Acuerdos = from integrantes_X_Acuerdo in acuerdosContext.integrante_X_Acuerdo
                                         where integrantes_X_Acuerdo.valido && integrantes_X_Acuerdo.acuerdoId == acuerdoId
                                         select integrantes_X_Acuerdo;

            return await integrantes_X_Acuerdos.ToListAsync();
        }
    }
}
