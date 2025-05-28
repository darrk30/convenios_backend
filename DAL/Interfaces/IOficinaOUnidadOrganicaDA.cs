using DAL.Contexts;
using Entities;

namespace DAL.Interfaces
{
    public interface IOficinaOUnidadOrganicaDA
    {
        Task<int> getNumberOfOficinas(AcuerdosContext acuerdosContext);
        Task<OficinaOUnidadOrganicaBE?> getOficinaById(AcuerdosContext acuerdosContext, int oficinaId);
        Task<OficinaOUnidadOrganicaBE?> getOficinaByNombre(AcuerdosContext acuerdosContext, string nombre);
        Task<OficinaOUnidadOrganicaBE?> getOficinaBySiglas(AcuerdosContext acuerdosContext, string siglas);
        Task<List<OficinaOUnidadOrganicaBE>> getAllOficinas(AcuerdosContext acuerdosContext);
        Task<List<OficinaOUnidadOrganicaBE>> getListaOficinas(AcuerdosContext acuerdosContext, int numberRecordsToSkip, int sizeToTake);
        Task<OficinaOUnidadOrganicaBE> guardarNuevaOficina(AcuerdosContext acuerdosContext, OficinaOUnidadOrganicaBE oficina);
        Task<OficinaOUnidadOrganicaBE> actualizarOficina(AcuerdosContext acuerdosContext, OficinaOUnidadOrganicaBE oficina);
    }
}
