using DAL.Contexts;
using DAL.Interfaces;
using DTO.Response;
using BL.Interfaces;

namespace BL.Services
{
    public class SectorPublicoPrivadoService: ISectorPublicoPrivadoService
    {
        private readonly AcuerdosContext _acuerdosContext;
        private readonly ISectorPublicoPrivadoDA _sectorPublicoPrivadoDA;

        public SectorPublicoPrivadoService(AcuerdosContext acuerdosContext, ISectorPublicoPrivadoDA sectorPublicoPrivadoDA)
        {
            _acuerdosContext = acuerdosContext;
            _sectorPublicoPrivadoDA = sectorPublicoPrivadoDA;
        }

        public async Task<List<ComboResponse>> getCombo()
        {
            var sectores = await _sectorPublicoPrivadoDA.getAllSectorPublicoPrivado(_acuerdosContext);

            var sectoresResponse = (from sector in sectores
                                  select new ComboResponse
                                  {
                                      id = sector.id,
                                      nombre = sector.nombre
                                  }).ToList();

            return sectoresResponse;
        }
    }
}
