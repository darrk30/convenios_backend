using DAL.Contexts;
using Entities;

namespace DAL.Interfaces
{
    public interface IInstitucionDA
    {
        Task<List<InstitucionBE>> getAllInstituciones(AcuerdosContext acuerdosContext);
    }
}
