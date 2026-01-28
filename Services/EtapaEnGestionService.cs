using AutoMapper;
using wsConvenios.Models;
using wsConvenios.Repositories;

namespace wsConvenios.Services
{
    public class EtapaEnGestionService : IEtapaEnGestionService
    {
        private readonly IEtapaEnGestionRepository _etapaEnGestionRepository;
        private readonly IMapper _mapper;
        public EtapaEnGestionService(
            IEtapaEnGestionRepository etapaEnGestionRepository,
            IMapper mapper
        )
        {
            _mapper = mapper;
            _etapaEnGestionRepository = etapaEnGestionRepository;
        }

        public async Task<IEnumerable<EtapaEnGestionResponse>> GetAllAsync()
        {
            var lista = await _etapaEnGestionRepository.GetAllAsync();

            return _mapper.Map<List<EtapaEnGestionResponse>>(lista);
        }
    }
}
