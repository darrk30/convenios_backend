using DAL.Contexts;
using Entities;

namespace DAL.Interfaces
{
    public interface ISectorPublicoPrivadoDA
    {
        Task<List<SectorPublicoPrivadoBE>> getAllSectorPublicoPrivado(AcuerdosContext acuerdosContext);
    }
}
