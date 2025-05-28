using DAL.Interfaces;
using DAL.Contexts;
using Microsoft.EntityFrameworkCore;
using Entities;

namespace DAL.Repositories
{
    public class OficinaOUnidadOrganicaDA: IOficinaOUnidadOrganicaDA
    {
        public async Task<int> getNumberOfOficinas(AcuerdosContext acuerdosContext)
        {
            var count = (from oficina in acuerdosContext.oficinas
                         where oficina.valido
                         select oficina.id
                         ).CountAsync();
            return await count;
        }        
        public async Task<OficinaOUnidadOrganicaBE?> getOficinaById(AcuerdosContext acuerdosContext, int oficinaId)
        {
            var query = (from oficina in acuerdosContext.oficinas
                         where oficina.id == oficinaId && oficina.valido
                         select oficina
                         );
            return await query.FirstOrDefaultAsync();
        }

        public async Task<OficinaOUnidadOrganicaBE?> getOficinaByNombre(AcuerdosContext acuerdosContext, string nombre)
        {
            var query = (from oficina in acuerdosContext.oficinas
                         where oficina.nombre == nombre && oficina.valido
                         select oficina
                         );
            return await query.FirstOrDefaultAsync();
        }
        public async Task<OficinaOUnidadOrganicaBE?> getOficinaBySiglas(AcuerdosContext acuerdosContext, string siglas)
        {
            var query = (from oficina in acuerdosContext.oficinas
                         where oficina.siglas == siglas && oficina.valido
                         select oficina
                         );
            return await query.FirstOrDefaultAsync();
        }

        public async Task<List<OficinaOUnidadOrganicaBE>> getAllOficinas(AcuerdosContext acuerdosContext)
        {
            var query = (from oficina in acuerdosContext.oficinas
                         where oficina.valido
                         select oficina
                         );
            return await query.OrderBy(oficina => oficina.nombre).ToListAsync();
        }

        public async Task<List<OficinaOUnidadOrganicaBE>> getListaOficinas(AcuerdosContext acuerdosContext, int numberRecordsToSkip, int sizeToTake)
        {
            var query = (from oficina in acuerdosContext.oficinas
                         where oficina.valido
                         select oficina
                         )
                         .OrderBy(oficina => oficina.nombre)
                         .Skip(numberRecordsToSkip).Take(sizeToTake);
            return await query.ToListAsync();
        }

        public async Task<OficinaOUnidadOrganicaBE> guardarNuevaOficina(AcuerdosContext acuerdosContext, OficinaOUnidadOrganicaBE oficina)
        {
            await acuerdosContext.oficinas.AddAsync(oficina);
            await acuerdosContext.SaveChangesAsync();
            return oficina;
        }

        public async Task<OficinaOUnidadOrganicaBE> actualizarOficina(AcuerdosContext acuerdosContext, OficinaOUnidadOrganicaBE oficina)
        {
            var updatedEntity = acuerdosContext.oficinas.Update(oficina);
            await acuerdosContext.SaveChangesAsync();
            return updatedEntity.Entity;
        }
    }
}
