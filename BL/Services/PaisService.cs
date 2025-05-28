using DAL.Contexts;
using BL.Interfaces;
using DAL.Interfaces;
using DTO.Response;

namespace BL.Services
{
    public class PaisService: IPaisService
    {
        private readonly AcuerdosContext _acuerdosContext;
        private readonly IPaisDA _paisDA;

        public PaisService(AcuerdosContext acuerdosContext, IPaisDA paisDA)
        {
            _acuerdosContext = acuerdosContext;
            _paisDA = paisDA;
        }

        public async Task<List<ComboResponse>> getCombo()
        {
            var paises = await _paisDA.getAllPaises(_acuerdosContext);

            var paisesResponse = (from pais in paises
                                 select new ComboResponse
                                 {
                                     id = pais.id,
                                     nombre = pais.nombre
                                 }).ToList();

            return paisesResponse;
        }
    }
}
