using DAL.Interfaces;
using DAL.Contexts;
using Microsoft.EntityFrameworkCore;
using Entities;

namespace DAL.Repositories
{
    public class ProponenteDA: IProponenteDA
    {
        public async Task<List<ProponenteBE>> guardarProponentes(AcuerdosContext acuerdosContext, List<ProponenteBE> proponentes)
        {
            await acuerdosContext.proponente.AddRangeAsync(proponentes);
            await acuerdosContext.SaveChangesAsync();
            return proponentes;            
        }

        public async Task eliminarProponentesByAcuerdoId(AcuerdosContext acuerdosContext, int acuerdoId)
        {
            var proponentes = from proponente in acuerdosContext.proponente
                              where proponente.acuerdoId == acuerdoId
                              select proponente;

            acuerdosContext.RemoveRange(proponentes);
            await acuerdosContext.SaveChangesAsync();
        }

        public async Task<List<ProponenteBE>> getProponentesByAcuerdoId(AcuerdosContext acuerdosContext, int acuerdoId)
        {
            var proponentes = from proponente in acuerdosContext.proponente
                              where proponente.valido && proponente.acuerdoId == acuerdoId
                              select proponente;
            return await proponentes.ToListAsync();
        }
    }
}
