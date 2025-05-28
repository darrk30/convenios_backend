using DAL.Contexts;
using Entities;
using DAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class InstitucionDA: IInstitucionDA
    {
        public async Task<List<InstitucionBE>> getAllInstituciones(AcuerdosContext acuerdosContext)
        {
            var query = from institucion in acuerdosContext.institucion
                        where institucion.valido
                        select institucion;                                                
            return await query.ToListAsync();
        }
    }
}
