using DAL.Contexts;
using DAL.Interfaces;
using Entities;
using Microsoft.EntityFrameworkCore;


namespace DAL.Repositories
{
    public class TipoCoordinadorExternoDA: ITipoCoordinadorExternoDA
    {
        public async Task<List<TipoCoordinadorExternoBE>> getAllTiposCoordinadoresExternos(AcuerdosContext acuerdosContext)
        {
            var query = from tipo in acuerdosContext.tipoCoordinadorExterno
                        where tipo.valido
                        select tipo;
            return await query.ToListAsync();
        }
    }
}
