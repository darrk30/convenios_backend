using DAL.Contexts;
using Entities;

namespace DAL.Interfaces
{
    public interface IProponenteDA
    {
        Task<List<ProponenteBE>> guardarProponentes(AcuerdosContext acuerdosContext, List<ProponenteBE> proponentes);
        Task eliminarProponentesByAcuerdoId(AcuerdosContext acuerdosContext, int acuerdoId);
        Task<List<ProponenteBE>> getProponentesByAcuerdoId(AcuerdosContext acuerdosContext, int acuerdoId);
    }
}
