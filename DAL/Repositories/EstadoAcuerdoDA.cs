using DAL.Contexts;
using DAL.Interfaces;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class EstadoAcuerdoDA: IEstadoAcuerdoDA
    {
        public async Task<int> getNumberOfEstadoAcuerdos(AcuerdosContext acuerdosContext)
        {
            var count = (from estado in acuerdosContext.estadoAcuerdo
                         where estado.valido
                         select estado.id
                         ).CountAsync();
            return await count;
        }

        public async Task<EstadoAcuerdoBE?> getEstadoAcuerdoById(AcuerdosContext acuerdosContext, int estadoAcuerdoId)
        {
            var query = (from estado in acuerdosContext.estadoAcuerdo
                         where estado.id == estadoAcuerdoId && estado.valido
                         select estado
                         );
            return await query.FirstOrDefaultAsync();
        }

        public async Task<EstadoAcuerdoBE?> getEstadoAcuerdoByNombre(AcuerdosContext acuerdosContext, string nombre)
        {
            var query = (from estado in acuerdosContext.estadoAcuerdo
                         where estado.nombre == nombre && estado.valido
                         select estado
                         );
            return await query.FirstOrDefaultAsync();
        }

        public async Task<List<EstadoAcuerdoBE>> getAllEstadosAcuerdos(AcuerdosContext acuerdosContext)
        {
            var query = (from estado in acuerdosContext.estadoAcuerdo
                         where estado.valido
                         select estado
                         );
            return await query.OrderBy(estado => estado.nombre).ToListAsync();
        }

        public async Task<List<EstadoAcuerdoBE>> getListaEstadoAcuerdos(AcuerdosContext acuerdosContext, int numberRecordsToSkip, int sizeToTake)
        {
            var query = (from estado in acuerdosContext.estadoAcuerdo
                         where estado.valido
                         select estado
                         )
                         .OrderBy(estado => estado.nombre)
                         .Skip(numberRecordsToSkip).Take(sizeToTake);
            return await query.ToListAsync();
        }

        public async Task<EstadoAcuerdoBE> guardarNuevoEstadoAcuerdo(AcuerdosContext acuerdosContext, EstadoAcuerdoBE estadoAcuerdo)
        {
            await acuerdosContext.estadoAcuerdo.AddAsync(estadoAcuerdo);
            await acuerdosContext.SaveChangesAsync();
            return estadoAcuerdo;
        }

        public async Task<EstadoAcuerdoBE> actualizarEstadoAcuerdo(AcuerdosContext acuerdosContext, EstadoAcuerdoBE estadoAcuerdo)
        {
            var updatedEntity = acuerdosContext.estadoAcuerdo.Update(estadoAcuerdo);
            await acuerdosContext.SaveChangesAsync();
            return updatedEntity.Entity;
        }
    }
}
