namespace BL.Interfaces
{
    public interface IReportingService
    {
        Task<byte[]> GenerarReporteListaConvenios(DateTime? fechaInicioToLookFor, DateTime? fechaFinToLookFor, int? estadoAcuerdoId, int? modalidadConvenioId, int? integranteId, int? paisId, int? tipoInstitucionId, int? sectorPublicPrivadoId);
    }
}
