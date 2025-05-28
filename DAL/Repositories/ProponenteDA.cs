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
    }
}
