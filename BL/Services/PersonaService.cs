using DAL.Contexts;
using DAL.Interfaces;
using DTO.Response;
using BL.Interfaces;

namespace BL.Services
{
    public class PersonaService: IPersonaService
    {
        private readonly AcuerdosContext _acuerdosContext;
        private readonly IPersonaDA _personaDA;

        public PersonaService(AcuerdosContext acuerdosContext, IPersonaDA personaDA)
        {
            _acuerdosContext = acuerdosContext;
            _personaDA = personaDA;
        }

        public async Task<List<ComboResponse>> getComboByOficinaId(int oficinaId)
        {
            var personas = await _personaDA.getAllPersonasByOficinaId(_acuerdosContext, oficinaId);
            var personasResponse = (from persona in personas
                                    select new ComboResponse
                                    {
                                        id = persona.id,
                                        nombre = $"{persona.nombres} {persona.apellidos}".Trim(),
                                    }).ToList();

            return personasResponse;
        }
    }
}
