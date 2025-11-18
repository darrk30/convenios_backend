using wsConvenios.Entities;


namespace wsConvenios.Repositories
{
    public interface IEvaluacionAnualPlanTrabajoRepository
    {
        IQueryable<EvaluacionAnualPlanTrabajoEntity> AsQueryable();
        Task<IEnumerable<EvaluacionAnualPlanTrabajoEntity>> GetAllByIdConvenioAsync(int ideConvenio);
        Task<IEnumerable<EvaluacionAnualPlanTrabajoEntity>> GetAllAsync();
        Task<EvaluacionAnualPlanTrabajoEntity> GetByUuidAsync(Guid uuid);
        Task<EvaluacionAnualPlanTrabajoEntity> GetByIdAsync(int id);
        Task<EvaluacionAnualPlanTrabajoEntity> AddAsync(EvaluacionAnualPlanTrabajoEntity entidad);
        Task<EvaluacionAnualPlanTrabajoEntity> UpdateAsync(EvaluacionAnualPlanTrabajoEntity entidad);
        Task DeleteAsync(int id);
        Task DeleteByIdConvenioAsync(int ideConvenio);
    }
}
