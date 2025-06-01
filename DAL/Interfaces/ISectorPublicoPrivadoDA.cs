using DAL.Contexts;
using Entities;

namespace DAL.Interfaces
{
    public interface ISectorPublicoPrivadoDA
    {
        Task<List<SectorPublicoPrivadoBE>> getAllSectorPublicoPrivado(AcuerdosContext acuerdosContext);
        Task<SectorPublicoPrivadoBE?> getSectorPublicoPrivadoById(AcuerdosContext acuerdosContext, int sectorId);
        Task<string?> getSectorPublicoPrivadoNombreById(AcuerdosContext acuerdosContext, int sectorId);
    }
}
