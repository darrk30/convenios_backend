using wsConvenios.Entitys;


namespace wsConvenios.Repositorys
{
    public interface IEvaluacionAnualRepository
    {
        IQueryable<EvaluacionAnualEntity> AsQueryable();
        Task<IEnumerable<EvaluacionAnualEntity>> GetAllByIdConvenioAsync(int ideConvenio);
        Task<IEnumerable<EvaluacionAnualEntity>> GetAllAsync();
        Task<EvaluacionAnualEntity> GetByIdAsync(int id);
        Task<EvaluacionAnualEntity> AddAsync(EvaluacionAnualEntity entidad);
        Task<EvaluacionAnualEntity> UpdateAsync(EvaluacionAnualEntity entidad);
        Task DeleteAsync(int id);
        Task DeleteByIdConvenioAsync(int ideConvenio);
    }
}
