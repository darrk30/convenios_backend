using DAL.Contexts;
using DAL.Interfaces;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class PaisDA: IPaisDA
    {
        public async Task<List<PaisBE>> getAllPaises(AcuerdosContext acuerdosContext)
        {
            var query = (from pais in acuerdosContext.pais
                         where pais.valido
                         select pais
                         ).GroupBy(pais => pais.id)
                         .Select(group => group.First())
                         .ToListAsync();
            return await query;
        }
        public async Task<PaisBE?> getPaisById(AcuerdosContext acuerdosContext, int paisId)
        {
            var query = (from pais in acuerdosContext.pais
                         where pais.valido && pais.id == paisId
                         select pais
                         ).FirstOrDefaultAsync();
            return await query;
        }

        public async Task<string?> getPaisNombreById(AcuerdosContext acuerdosContext, int paisId)
        {
            var pais = await getPaisById(acuerdosContext, paisId);
            return pais?.nombre;
        }
    }
}
