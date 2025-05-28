using DAL.Interfaces;
using DAL.Contexts;
using Microsoft.EntityFrameworkCore;
using Entities;
using DTO.Request;

namespace DAL.Repositories
{
    public class AcuerdoDA: IAcuerdoDA
    {
        public async Task<int> getNumberOfAcuerdosByTipoAcuerdoId(AcuerdosContext acuerdosContext, int tipoAcuerdoId)
        {
            var count = (from acuerdo in acuerdosContext.acuerdo
                         where acuerdo.valido && (acuerdo.tipoAcuerdoId == tipoAcuerdoId)
                         select acuerdo.id
                         ).CountAsync();
            return await count;
        }

        public async Task<List<int>> getYearsInicioByTipoAcuerdoId(AcuerdosContext acuerdosContext, int tipoAcuerdoId)
        {
            var query = (from acuerdo in acuerdosContext.acuerdo
                         where acuerdo.valido && (acuerdo.tipoAcuerdoId == tipoAcuerdoId)
                         select acuerdo.fechaInicio.Year)
                         .GroupBy((year) => year)
                         .Select(g => g.First());

            return await query.ToListAsync();
        }

        public async Task<AcuerdoBE?> getAcuerdoById(AcuerdosContext acuerdosContext, int acuerdoId)
        {
            var query = (from acuerdo in acuerdosContext.acuerdo
                         where acuerdo.id == acuerdoId && acuerdo.valido
                         select acuerdo
                         );
            return await query.FirstOrDefaultAsync();
        }

        public async Task<AcuerdoBE?> getAcuerdoByNombre(AcuerdosContext acuerdosContext, string nombre)
        {
            var query = (from acuerdo in acuerdosContext.acuerdo
                         where acuerdo.nombre == nombre && acuerdo.valido
                         select acuerdo
                         );
            return await query.FirstOrDefaultAsync();
        }

        public async Task<List<AcuerdoBE>> getAllAcuerdosByTipoAcuerdoId(AcuerdosContext acuerdosContext, int tipoAcuerdoId)
        {
            var query = (from acuerdo in acuerdosContext.acuerdo
                         where acuerdo.valido && (acuerdo.tipoAcuerdoId == tipoAcuerdoId)
                         select acuerdo
                         );
            return await query.OrderBy(acuerdo => acuerdo.nombre).ToListAsync();
        }

        public async Task<List<AcuerdoBE>> getListaAcuerdosByTipoAcuerdoId(AcuerdosContext acuerdosContext, int tipoAcuerdoId, ConveniosQueryParams queryParams, DateTime? fechaInicioToLookFor, DateTime? fechaFinToLookFor, int numberRecordsToSkip, int sizeToTake)
        {
            var query = (from acuerdo in acuerdosContext.acuerdo
                         join integrante_X_Acuerdo in acuerdosContext.integrante_X_Acuerdo 
                         on acuerdo.id equals integrante_X_Acuerdo.acuerdoId
                         join institucion in acuerdosContext.institucion
                         on integrante_X_Acuerdo.integranteId equals institucion.integranteId
                         where acuerdo.valido 
                         && (acuerdo.tipoAcuerdoId == tipoAcuerdoId) 
                         && ((queryParams.estadoAcuerdoId == null) || (acuerdo.estadoAcuerdoId == queryParams.estadoAcuerdoId))
                         && ((queryParams.modalidadConvenioId == null) || (acuerdo.modalidadConvenioId == queryParams.modalidadConvenioId))
                         && ((queryParams.integranteId == null) || (institucion.integranteId == queryParams.integranteId))
                         && ((queryParams.paisId == null) || (institucion.paisId == queryParams.paisId))
                         && ((queryParams.tipoInstitucionId == null) || (institucion.tipoInstitucionId == queryParams.tipoInstitucionId))
                         && ((queryParams.sectorPublicPrivadoId == null) || (institucion.sectorPublicPrivadoId == queryParams.sectorPublicPrivadoId))
                         && ((fechaInicioToLookFor == null) || (acuerdo.fechaInicio >= fechaInicioToLookFor))
                         && ((fechaFinToLookFor == null) || (acuerdo.fechaInicio <= fechaFinToLookFor))
                         select acuerdo
                         )
                         .OrderBy(modalidad => modalidad.nombre)
                         .Skip(numberRecordsToSkip).Take(sizeToTake);
            return await query.ToListAsync();
        }

        public async Task<AcuerdoBE> guardarNuevoAcuerdo(AcuerdosContext acuerdosContext, AcuerdoBE acuerdo)
        {
            await acuerdosContext.acuerdo.AddAsync(acuerdo);
            await acuerdosContext.SaveChangesAsync();
            return acuerdo;
        }

        public async Task<AcuerdoBE> actualizarAcuerdo(AcuerdosContext acuerdosContext, AcuerdoBE acuerdo)
        {
            var updatedEntity = acuerdosContext.acuerdo.Update(acuerdo);
            await acuerdosContext.SaveChangesAsync();
            return updatedEntity.Entity;
        }
    }
}
