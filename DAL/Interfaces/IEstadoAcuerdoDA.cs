using DAL.Contexts;
using Entities;

namespace DAL.Interfaces
{
    public interface IEstadoAcuerdoDA
    {
        Task<int> getNumberOfEstadoAcuerdos(AcuerdosContext acuerdosContext);
        Task<EstadoAcuerdoBE?> getEstadoAcuerdoById(AcuerdosContext acuerdosContext, int estadoAcuerdoId);
        Task<EstadoAcuerdoBE?> getEstadoAcuerdoByNombre(AcuerdosContext acuerdosContext, string nombre);
        Task<List<EstadoAcuerdoBE>> getAllEstadosAcuerdos(AcuerdosContext acuerdosContext);
        Task<List<EstadoAcuerdoBE>> getListaEstadoAcuerdos(AcuerdosContext acuerdosContext, int numberRecordsToSkip, int sizeToTake);
        Task<EstadoAcuerdoBE> guardarNuevoEstadoAcuerdo(AcuerdosContext acuerdosContext, EstadoAcuerdoBE estadoAcuerdo);
        Task<EstadoAcuerdoBE> actualizarEstadoAcuerdo(AcuerdosContext acuerdosContext, EstadoAcuerdoBE estadoAcuerdo);
    }
}
