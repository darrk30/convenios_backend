using AutoMapper;
using wsConvenios.Models;
using wsConvenios.Repositories;

namespace wsConvenios.Services
{
    public class ActividadEnGestionService : IActividadEnGestionService
    {
        private readonly IActividadEnGestionRepository _actividadEnGestionRepository;
        private readonly IMapper _mapper;
        public ActividadEnGestionService(
            IActividadEnGestionRepository actividadEnGestionRepository,
            IMapper mapper
        )
        {
            _mapper = mapper;
            _actividadEnGestionRepository = actividadEnGestionRepository;
        }

        public async Task<IEnumerable<ActividadEnGestionResponse>> GetAllByIdeEtapaEnGestionAsync(int ideEtapaEnGestion)
        {
            var lista = await _actividadEnGestionRepository.GetAllByIdeEtapaEnGestionAsync(ideEtapaEnGestion);

            return _mapper.Map<List<ActividadEnGestionResponse>>(lista);
        }
    }
}
