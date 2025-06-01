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

        public async Task<TipoInstitucionBE?> getTipoInstitucionById(AcuerdosContext acuerdosContext, int tipoInstitucionId)
        {
            var query = (from tipoInstitucion in acuerdosContext.tipoInstitucion
                         where tipoInstitucion.valido && tipoInstitucion.id == tipoInstitucionId
                         select tipoInstitucion
                         ).FirstOrDefaultAsync();
            return await query;
        }
        public async Task<string?> getTipoInstitucionNombreById(AcuerdosContext acuerdosContext, int tipoInstitucionId)
        {
            var tipoInstitucion = await getTipoInstitucionById(acuerdosContext, tipoInstitucionId);
            return tipoInstitucion?.nombre;
        }
    }
}
