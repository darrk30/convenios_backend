using DAL.Contexts;
using Entities;

namespace DAL.Interfaces
{
    public interface IProponenteDA
    {
        Task<List<ProponenteBE>> guardarProponentes(AcuerdosContext acuerdosContext, List<ProponenteBE> proponentes);
    }
}
