using DAL.Contexts;
using Entities;

namespace DAL.Interfaces
{
    public interface ITipoCoordinadorExternoDA
    {
        Task<List<TipoCoordinadorExternoBE>> getAllTiposCoordinadoresExternos(AcuerdosContext acuerdosContext);
    }
}
