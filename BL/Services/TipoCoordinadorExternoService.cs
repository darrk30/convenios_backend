using DAL.Contexts;
using DAL.Interfaces;
using DTO.Response;
using BL.Interfaces;

namespace BL.Services
{
    public class TipoCoordinadorExternoService: ITipoCoordinadorExternoService
    {
        private readonly AcuerdosContext _acuerdosContext;
        private readonly ITipoCoordinadorExternoDA _tipoCoordinadorExternoDA;

        public TipoCoordinadorExternoService(AcuerdosContext acuerdosContext, ITipoCoordinadorExternoDA tipoCoordinadorExternoDA)
        {
            _acuerdosContext = acuerdosContext;
            _tipoCoordinadorExternoDA = tipoCoordinadorExternoDA;
        }

        public async Task<List<ComboResponse>> getCombo()
        {
            var tipos = await _tipoCoordinadorExternoDA.getAllTiposCoordinadoresExternos(_acuerdosContext);
            var tiposCoordinadoresExternoResponse = (from tipo in tipos
                                                    select new ComboResponse
                                                    {
                                                        id = tipo.id,
                                                        nombre = tipo.nombre,
                                                    }).ToList();

            return tiposCoordinadoresExternoResponse;
        }
    }
}
