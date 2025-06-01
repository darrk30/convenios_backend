using DAL.Contexts;
using DAL.Interfaces;
using BL.Interfaces;
using DTO.Response;
using DAL.Repositories;
using Entities;

namespace BL.Services
{
    public class InstitucionService: IInstitucionService
    {
        private readonly AcuerdosContext _acuerdosContext;
        private readonly IInstitucionDA _institucionDA;
        private readonly IPaisDA _paisDA;
        private readonly ITipoInstitucionDA _tipoInstitucionDA;
        private readonly ISectorPublicoPrivadoDA _sectorPublicPrivadoDA;

        public InstitucionService(AcuerdosContext acuerdosContext, IInstitucionDA institucionDA, IPaisDA paisDA, ITipoInstitucionDA tipoInstitucionDA, ISectorPublicoPrivadoDA sectorPublicPrivadoDA)
        {
            _acuerdosContext = acuerdosContext;
            _institucionDA = institucionDA;
            _paisDA = paisDA;
            _tipoInstitucionDA = tipoInstitucionDA;
            _sectorPublicPrivadoDA = sectorPublicPrivadoDA;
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

        public async Task<InstitucionResponse?> getInstitucionById(int institucionId)
        {
            var institucion = await _institucionDA.getInstitucionById(_acuerdosContext, institucionId);

            if (institucion is null)
            {
                return null;
            }

            return new InstitucionResponse
            {
                id = institucionId,
                nombre = institucion.nombre,
                pais = await _paisDA.getPaisNombreById(_acuerdosContext, institucion.paisId),
                tipoInstitucion = await _tipoInstitucionDA.getTipoInstitucionNombreById(_acuerdosContext, institucion.tipoInstitucionId),
                sectorPublicPrivado = await _sectorPublicPrivadoDA.getSectorPublicoPrivadoNombreById(_acuerdosContext, institucion.sectorPublicPrivadoId),
                telefono = institucion.telefono,
                correo = institucion.correo,
                domicilioFiscal = institucion.domicioFiscal
            };
        }
    }
}
