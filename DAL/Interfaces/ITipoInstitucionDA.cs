using DAL.Contexts;
using Entities;

namespace DAL.Interfaces
{
    public interface ITipoInstitucionDA
    {
        Task<List<TipoInstitucionBE>> getAllTiposInstituciones(AcuerdosContext acuerdosContext);
        Task<TipoInstitucionBE?> getTipoInstitucionById(AcuerdosContext acuerdosContext, int tipoInstitucionId);
        Task<string?> getTipoInstitucionNombreById(AcuerdosContext acuerdosContext, int tipoInstitucionId);

    }
}
