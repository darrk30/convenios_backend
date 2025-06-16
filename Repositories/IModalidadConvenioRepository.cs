using wsConvenios.Entitys;


namespace wsConvenios.Repositorys
{
    public interface IModalidadConvenioRepository
    {
        IQueryable<ModalidadConvenioEntity> AsQueryable();
        Task<IEnumerable<ModalidadConvenioEntity>> GetAllAsync();
        Task<ModalidadConvenioEntity> GetByIdAsync(int id);
        Task<ModalidadConvenioEntity> AddAsync(ModalidadConvenioEntity entidad);
        Task<ModalidadConvenioEntity> UpdateAsync(ModalidadConvenioEntity entidad);
        Task DeleteAsync(int id);
    }
}
