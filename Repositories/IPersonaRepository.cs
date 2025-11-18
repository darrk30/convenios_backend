using wsConvenios.Entities;


namespace wsConvenios.Repositories
{
    public interface IPersonaRepository
    {
        IQueryable<PersonaEntity> AsQueryable();
        Task<IEnumerable<PersonaEntity>> GetAllPersonaByIdOficinaAsync(int ideOficina);
        Task<IEnumerable<PersonaEntity>> GetAllAsync();
        Task<PersonaEntity> GetByIdAsync(int id);
        Task<PersonaEntity> GetByEmailItpAsync(string email);
        Task<PersonaEntity> AddAsync(PersonaEntity entidad);
        Task<PersonaEntity> UpdateAsync(PersonaEntity entidad);
        Task DeleteAsync(int id);
    }
}
