using DAL.Contexts;
using DAL.Interfaces;
using Entities;
using Microsoft.EntityFrameworkCore;


namespace DAL.Repositories
{
    public class TipoInstitucionDA: ITipoInstitucionDA
    {
        public async Task<List<TipoInstitucionBE>> getAllTiposInstituciones(AcuerdosContext acuerdosContext)
        {
            var query = (from tipoInstitucion in acuerdosContext.tipoInstitucion
                         where tipoInstitucion.valido
                         select tipoInstitucion
                         ).GroupBy(tipoInstitucion => tipoInstitucion.id)
                         .Select(group => group.First())
                         .ToListAsync();
            return await query;
        }
    }
}
