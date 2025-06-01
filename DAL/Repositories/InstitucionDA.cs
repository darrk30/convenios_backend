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

        public async Task<InstitucionBE?> getInstitucionById(AcuerdosContext acuerdosContext, int institucionId)
        {
            var query = from institucion in acuerdosContext.institucion
                        where institucion.valido && institucion.id == institucionId
                        select institucion;
            return await query.FirstOrDefaultAsync();
        }

        public async Task<string?> getInstitucionNombreById(AcuerdosContext acuerdosContext, int institucionId)
        {
            var institucion = await getInstitucionById(acuerdosContext, institucionId);
            return institucion?.nombre;
        }
    }
}
