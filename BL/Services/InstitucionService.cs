using DAL.Contexts;
using DAL.Interfaces;
using BL.Interfaces;
using DTO.Response;

namespace BL.Services
{
    public class InstitucionService: IInstitucionService
    {
        private readonly AcuerdosContext _acuerdosContext;
        private readonly IInstitucionDA _institucionDA;

        public InstitucionService(AcuerdosContext acuerdosContext, IInstitucionDA institucionDA)
        {
            _acuerdosContext = acuerdosContext;
            _institucionDA = institucionDA;
        }

        public async Task<List<ComboResponse>> getCombo()
        {
            var instituciones = await _institucionDA.getAllInstituciones(_acuerdosContext);

            var institucionesResponse = from institucion in instituciones
                                        select new ComboResponse
                                        {
                                            id = institucion.id,
                                            nombre = institucion.nombre
                                        };
            return institucionesResponse.ToList();
        }
    }
}
