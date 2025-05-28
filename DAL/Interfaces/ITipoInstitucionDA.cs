using DAL.Contexts;
using Entities;

namespace DAL.Interfaces
{
    public interface ITipoInstitucionDA
    {
        Task<List<TipoInstitucionBE>> getAllTiposInstituciones(AcuerdosContext acuerdosContext);
    }
}
