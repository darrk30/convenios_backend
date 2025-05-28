using DAL.Contexts;
using DAL.Interfaces;

using Entities;

namespace DAL.Repositories
{
    public class CoordinadorProponenteDA: ICoordinadorProponenteDA
    {
        public async Task<CoordinadorProponenteBE> guardarCoordinadorProponente(AcuerdosContext acuerdosContext, CoordinadorProponenteBE coordinador)
        {
            await acuerdosContext.coordinadorProponente.AddAsync(coordinador);
            await acuerdosContext.SaveChangesAsync();
            return coordinador;
        }
    }
}
