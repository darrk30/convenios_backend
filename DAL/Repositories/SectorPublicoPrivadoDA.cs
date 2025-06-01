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

        public async Task<SectorPublicoPrivadoBE?> getSectorPublicoPrivadoById(AcuerdosContext acuerdosContext, int sectorId)
        {
            var query = (from sector in acuerdosContext.sector
                         where sector.valido && sector.id == sectorId
                         select sector
                         ).FirstOrDefaultAsync();
            return await query;
        }
        public async Task<string?> getSectorPublicoPrivadoNombreById(AcuerdosContext acuerdosContext, int sectorId)
        {
            var sector = await getSectorPublicoPrivadoById(acuerdosContext, sectorId);
            return sector?.nombre;
        }
    }
}
