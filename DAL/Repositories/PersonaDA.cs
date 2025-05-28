using DAL.Interfaces;
using DAL.Contexts;
using Microsoft.EntityFrameworkCore;
using Entities;

namespace DAL.Repositories
{
    public class PersonaDA: IPersonaDA
    {
        public async Task<List<PersonaBE>> getAllPersonasByOficinaId(AcuerdosContext acuerdosContext, int oficinaId)
        {
            var query = (from persona in acuerdosContext.persona
                         where persona.valido && persona.oficinaId == oficinaId
                         select persona
                         );
            return await query.OrderBy(persona => persona.nombres).ToListAsync();
        }
    }
}
