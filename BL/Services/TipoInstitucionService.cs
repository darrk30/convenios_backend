using DAL.Contexts;
using DAL.Interfaces;
using DTO.Response;
using BL.Interfaces;

namespace BL.Services
{
    public class TipoInstitucionService: ITipoInstitucionService
    {
        private readonly AcuerdosContext _acuerdosContext;
        private readonly ITipoInstitucionDA _tipoInstitucionDA;

        public TipoInstitucionService(AcuerdosContext acuerdosContext, ITipoInstitucionDA tipoInstitucionDA)
        {
            _acuerdosContext = acuerdosContext;
            _tipoInstitucionDA = tipoInstitucionDA;
        }

        public async Task<List<ComboResponse>> getCombo()
        {
            var tiposInstituciones = await _tipoInstitucionDA.getAllTiposInstituciones(_acuerdosContext);

            var tiposInstitucionesResponse = (from tipoInstitucion in tiposInstituciones
                                              select new ComboResponse
                                              {
                                                  id = tipoInstitucion.id,
                                                  nombre = tipoInstitucion.nombre
                                              }).ToList();

            return tiposInstitucionesResponse;
        }
    }
}
