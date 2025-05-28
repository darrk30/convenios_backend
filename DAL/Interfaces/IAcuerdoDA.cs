using DAL.Contexts;
using DTO.Request;
using Entities;

namespace DAL.Interfaces
{
    public interface IAcuerdoDA
    {
        Task<int> getNumberOfAcuerdosByTipoAcuerdoId(AcuerdosContext acuerdosContext, int tipoAcuerdoId);
        Task<List<int>> getYearsInicioByTipoAcuerdoId(AcuerdosContext acuerdosContext, int tipoAcuerdoId);
        Task<AcuerdoBE?> getAcuerdoById(AcuerdosContext acuerdosContext, int acuerdoId);
        Task<AcuerdoBE?> getAcuerdoByNombre(AcuerdosContext acuerdosContext, string nombre);
        Task<List<AcuerdoBE>> getAllAcuerdosByTipoAcuerdoId(AcuerdosContext acuerdosContext, int tipoAcuerdoId);
        Task<List<AcuerdoBE>> getListaAcuerdosByTipoAcuerdoId(AcuerdosContext acuerdosContext, int tipoAcuerdoId, ConveniosQueryParams queryParams, DateTime? fechaInicioToLookFor, DateTime? fechaFinToLookFor, int numberRecordsToSkip, int sizeToTake);
        Task<AcuerdoBE> guardarNuevoAcuerdo(AcuerdosContext acuerdosContext, AcuerdoBE acuerdo);
        Task<AcuerdoBE> actualizarAcuerdo(AcuerdosContext acuerdosContext, AcuerdoBE acuerdo);
    }
}
