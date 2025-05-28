using DAL.Interfaces;
using DAL.Contexts;
using Microsoft.EntityFrameworkCore;
using Entities;


namespace DAL.Repositories
{
    public class ModalidadConvenioDA: IModalidadConvenioDA
    {
        public async Task<int> getNumberOfModalidadesConvenio(AcuerdosContext acuerdosContext)
        {
            var count = (from modalidad in acuerdosContext.ModalidadConvenio
                         where modalidad.valido
                         select modalidad.id
                         ).CountAsync();
            return await count;
        }

        public async Task<ModalidadConvenioBE?>  getModalidadConvenioById(AcuerdosContext acuerdosContext, int modalidadConvenioId)
        {
            var query = (from modalidad in acuerdosContext.ModalidadConvenio
                         where modalidad.id == modalidadConvenioId && modalidad.valido
                         select modalidad
                         );
            return await query.FirstOrDefaultAsync();
        }

        public async Task<ModalidadConvenioBE?> getModalidadConvenioByNombre(AcuerdosContext acuerdosContext, string nombre)
        {
            var query = (from modalidad in acuerdosContext.ModalidadConvenio
                         where modalidad.nombre == nombre && modalidad.valido
                         select modalidad
                         );
            return await query.FirstOrDefaultAsync();
        }
        
        public async Task<List<ModalidadConvenioBE>> getAllModalidadesConvenio(AcuerdosContext acuerdosContext)
        {
            var query = (from modalidad in acuerdosContext.ModalidadConvenio
                         where modalidad.valido
                         select modalidad
                         );
            return await query.OrderBy(modalidad => modalidad.nombre).ToListAsync();
        }

        public async Task<List<ModalidadConvenioBE>> getListaModalidadesConvenio(AcuerdosContext acuerdosContext, int numberRecordsToSkip, int sizeToTake)
        {
            var query = (from modalidad in acuerdosContext.ModalidadConvenio
                         where modalidad.valido                               
                         select modalidad
                         )
                         .OrderBy(modalidad => modalidad.nombre)
                         .Skip(numberRecordsToSkip).Take(sizeToTake);
            return await query.ToListAsync();
        }

        public async Task<ModalidadConvenioBE> guardarNuevaModalidadConvenio(AcuerdosContext acuerdosContext, ModalidadConvenioBE modalidadConvenio)
        {
            await acuerdosContext.ModalidadConvenio.AddAsync(modalidadConvenio);
            await acuerdosContext.SaveChangesAsync();
            return modalidadConvenio;
        }

        public async Task<ModalidadConvenioBE> actualizarModalidadConvenio(AcuerdosContext acuerdosContext, ModalidadConvenioBE modalidadConvenio)
        {            
            var updatedEntity = acuerdosContext.ModalidadConvenio.Update(modalidadConvenio);
            await acuerdosContext.SaveChangesAsync();
            return updatedEntity.Entity;
        }
    }
}
