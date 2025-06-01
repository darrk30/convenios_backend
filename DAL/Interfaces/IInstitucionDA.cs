using DAL.Contexts;
using Entities;

namespace DAL.Interfaces
{
    public interface IInstitucionDA
    {
        Task<List<InstitucionBE>> getAllInstituciones(AcuerdosContext acuerdosContext);
        Task<InstitucionBE?> getInstitucionById(AcuerdosContext acuerdosContext, int institucionId);
        Task<string?> getInstitucionNombreById(AcuerdosContext acuerdosContext, int institucionId);
    }
}
