using DAL.Contexts;
using Entities;

namespace DAL.Interfaces
{
    public interface IPersonaDA
    {
        Task<List<PersonaBE>> getAllPersonasByOficinaId(AcuerdosContext acuerdosContext, int oficinaId);
    }
}
