using wsConvenios.Entities;
using wsConvenios.Models;
using static wsConvenios.Repositories.EvaluacionAnualRepository;


namespace wsConvenios.Repositories
{
    public interface IEvaluacionAnualRepository
    {
        IQueryable<EvaluacionAnualEntity> AsQueryable();
        Task<IEnumerable<EvaluacionAnualEntity>> GetAllByIdConvenioAsync(int ideConvenio);
        Task<IEnumerable<EvaluacionAnualEntity>> GetAllByTipoEvaluacionAsync(int tipoEvaluacion);
        Task<IEnumerable<EvaluacionAnualEntity>> GetAllEvaluacionMensualAsync(string anio);
        Task<IEnumerable<EvaluacionAnualEntity>> GetAllEvaluacionMensualAsync(string? anio, int? ideConvenio, int? ideOficinaProponente, int? ideContraparte);

        Task<IEnumerable<EvaluacionAnualEntity>> GetAllFilteredAsync(int tipoEvaluacion, string? anio, IEnumerable<int>? ideTipoConvenio, int? ideEstadoConvenio,
            IEnumerable<int>? ideOficinaProponente, IEnumerable<int>? ideContraparte, IEnumerable<int>? idePais, int? ideConvenio);

        Task<IEnumerable<EvaluacionAnualEntity>> GetAllAsync();

        //Task<IEnumerable<EvaluacionAnualEntity>> GetAllExportAsync(EvaluacionAnualReportingQuery filterData);
        Task<EvaluacionAnualEntity> GetByIdAsync(int id);
        Task<EvaluacionAnualEntity> AddAsync(EvaluacionAnualEntity entidad);
        Task<EvaluacionAnualEntity> UpdateAsync(EvaluacionAnualEntity entidad);
        Task DeleteAsync(int id);
        Task DeleteByIdConvenioAsync(int ideConvenio);
    }
}
