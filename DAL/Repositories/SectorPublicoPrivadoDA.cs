using DAL.Contexts;
using DAL.Interfaces;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class SectorPublicoPrivadoDA: ISectorPublicoPrivadoDA
    {
        public async Task<List<SectorPublicoPrivadoBE>> getAllSectorPublicoPrivado(AcuerdosContext acuerdosContext)
        {
            var query = from sector in acuerdosContext.sector
                        where sector.valido
                        select sector;
            return await query.ToListAsync();
        }
    }
}
