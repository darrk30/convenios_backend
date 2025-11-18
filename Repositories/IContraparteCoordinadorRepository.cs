using wsConvenios.Entities;


namespace wsConvenios.Repositories
{
    public interface IContraparteCoordinadorRepository
    {
        IQueryable<ContraparteCoordinadorEntity> AsQueryable();
        Task<IEnumerable<ContraparteCoordinadorEntity>> GetAllContraparteCoordinadorByIdConvenioAsync(int ideConvenio);
        Task<IEnumerable<ContraparteCoordinadorEntity>> GetAllAsync();
        Task<ContraparteCoordinadorEntity> GetByIdAsync(int id);
        Task<ContraparteCoordinadorEntity> AddAsync(ContraparteCoordinadorEntity entidad);
        Task<ContraparteCoordinadorEntity> UpdateAsync(ContraparteCoordinadorEntity entidad);
        Task DeleteAsync(int id);
        Task DeleteByIdConvenioAsync(int ideConvenio);
    }
}
