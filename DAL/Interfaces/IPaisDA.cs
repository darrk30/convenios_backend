using DAL.Contexts;
using Entities;

namespace DAL.Interfaces
{
    public interface IPaisDA
    {
        Task<List<PaisBE>> getAllPaises(AcuerdosContext acuerdosContext);
    }
}
