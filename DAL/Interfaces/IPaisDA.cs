using DAL.Contexts;
using Entities;

namespace DAL.Interfaces
{
    public interface IPaisDA
    {
        Task<List<PaisBE>> getAllPaises(AcuerdosContext acuerdosContext);
        Task<PaisBE?> getPaisById(AcuerdosContext acuerdosContext, int paisId);
        Task<string?> getPaisNombreById(AcuerdosContext acuerdosContext, int paisId);
    }
}
