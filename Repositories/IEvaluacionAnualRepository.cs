using wsConvenios.Entities;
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

        Task<IEnumerable<EvaluacionAnualEntity>> GetAllAsync();
        Task<EvaluacionAnualEntity> GetByIdAsync(int id);
        Task<EvaluacionAnualEntity> AddAsync(EvaluacionAnualEntity entidad);
        Task<EvaluacionAnualEntity> UpdateAsync(EvaluacionAnualEntity entidad);
        Task DeleteAsync(int id);
        Task DeleteByIdConvenioAsync(int ideConvenio);
    }
}
