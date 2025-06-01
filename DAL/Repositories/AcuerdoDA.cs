using DAL.Interfaces;
using DAL.Contexts;
using Microsoft.EntityFrameworkCore;
using Entities;
using DTO.Request;
using DTO.Response;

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

        public async Task<int> getNumberOfFilteredAcuerdosByTipoAcuerdoId(AcuerdosContext acuerdosContext, int tipoAcuerdoId, ConveniosQueryParams queryParams, DateTime? fechaInicioToLookFor, DateTime? fechaFinToLookFor)
        {
            var count = (from acuerdo in acuerdosContext.acuerdo
                         join integrante_X_Acuerdo in acuerdosContext.integrante_X_Acuerdo
                         on acuerdo.id equals integrante_X_Acuerdo.acuerdoId into group1
                         from subgroup in group1.DefaultIfEmpty()
                         join institucion in acuerdosContext.institucion
                         on subgroup.integranteId equals institucion.integranteId into group2
                         from subgroup2 in group2.DefaultIfEmpty()
                         where acuerdo.valido
                         && (acuerdo.tipoAcuerdoId == tipoAcuerdoId)
                         && ((queryParams.estadoAcuerdoId == null) || (acuerdo.estadoAcuerdoId == queryParams.estadoAcuerdoId))
                         && ((queryParams.modalidadConvenioId == null) || (acuerdo.modalidadConvenioId == queryParams.modalidadConvenioId))
                         && ((queryParams.integranteId == null) || (subgroup2.integranteId == queryParams.integranteId))
                         && ((queryParams.paisId == null) || (subgroup2.paisId == queryParams.paisId))
                         && ((queryParams.tipoInstitucionId == null) || (subgroup2.tipoInstitucionId == queryParams.tipoInstitucionId))
                         && ((queryParams.sectorPublicPrivadoId == null) || (subgroup2.sectorPublicPrivadoId == queryParams.sectorPublicPrivadoId))
                         && ((fechaInicioToLookFor == null) || (acuerdo.fechaInicio >= fechaInicioToLookFor))
                         && ((fechaFinToLookFor == null) || (acuerdo.fechaInicio <= fechaFinToLookFor))
                         select acuerdo.id
                         )
                         .GroupBy(acuerdoId => acuerdoId)
                         .Select(group => group.First())
                         .CountAsync();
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
                         on acuerdo.id equals integrante_X_Acuerdo.acuerdoId into group1
                         from subgroup in group1.DefaultIfEmpty()
                         join institucion in acuerdosContext.institucion
                         on subgroup.integranteId equals institucion.integranteId into group2
                         from subgroup2 in group2.DefaultIfEmpty()
                         where acuerdo.valido 
                         && (acuerdo.tipoAcuerdoId == tipoAcuerdoId)
                         && ((queryParams.estadoAcuerdoId == null) || (acuerdo.estadoAcuerdoId == queryParams.estadoAcuerdoId))
                         && ((queryParams.modalidadConvenioId == null) || (acuerdo.modalidadConvenioId == queryParams.modalidadConvenioId))
                         && ((queryParams.integranteId == null) || (subgroup2.integranteId == queryParams.integranteId))
                         && ((queryParams.paisId == null) || (subgroup2.paisId == queryParams.paisId))
                         && ((queryParams.tipoInstitucionId == null) || (subgroup2.tipoInstitucionId == queryParams.tipoInstitucionId))
                         && ((queryParams.sectorPublicPrivadoId == null) || (subgroup2.sectorPublicPrivadoId == queryParams.sectorPublicPrivadoId))
                         && ((fechaInicioToLookFor == null) || (acuerdo.fechaInicio >= fechaInicioToLookFor))
                         && ((fechaFinToLookFor == null) || (acuerdo.fechaInicio <= fechaFinToLookFor))
                         select acuerdo
                         )
                         .GroupBy(acuerdo => acuerdo.id)
                         .Select(group => group.First())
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

        //public async Task<List<ComboResponse>> getListaContrapartesByAcuerdoId(AcuerdosContext acuerdosContext, int acuerdoId)
        //{
        //    var query = from integrante_X_Acuerdo in acuerdosContext.integrante_X_Acuerdo
        //                join institucion in acuerdosContext.institucion
        //                on integrante_X_Acuerdo.integranteId equals institucion.integranteId
        //                where integrante_X_Acuerdo.acuerdoId == acuerdoId
        //                select new ComboResponse
        //                {
        //                    id = institucion.id,
        //                    nombre = institucion.nombre
        //                };

        //    return await query.ToListAsync();
        //}
        public async Task<List<List<InstitucionBE>>> getListaContrapartes(AcuerdosContext acuerdosContext, List<AcuerdoBE> acuerdos)
        {
            var query = (from acuerdo in acuerdos
                         join integrante_X_Acuerdo in acuerdosContext.integrante_X_Acuerdo
                         on acuerdo.id equals integrante_X_Acuerdo.acuerdoId into group1
                         from subgroup in group1.DefaultIfEmpty()
                         join institucion in acuerdosContext.institucion
                         on subgroup?.integranteId equals institucion.integranteId into group2
                         from subgroup2 in group2.DefaultIfEmpty()
                         select new
                         {
                             acuerdo = acuerdo,
                             institucion = subgroup2
                         })
                         .GroupBy(acuerdo_institucion => acuerdo_institucion.acuerdo.id, acuerdo_institucion => acuerdo_institucion.institucion, (acuerdoId, instituciones) =>
                         (instituciones.ToList()[0] is null) ? new List<InstitucionBE>() : instituciones.ToList());

            return query.ToList();
        }

        public async Task<List<InstitucionBE>> getListaContrapartes(AcuerdosContext acuerdosContext, AcuerdoBE acuerdo)
        {
            var query = (from integrante_X_Acuerdo in acuerdosContext.integrante_X_Acuerdo
                         join institucion in acuerdosContext.institucion
                         on integrante_X_Acuerdo.integranteId equals institucion.integranteId into group2
                         from subgroup2 in group2.DefaultIfEmpty()
                         where integrante_X_Acuerdo.acuerdoId == acuerdo.id
                         select subgroup2
                         ).ToListAsync();

            return await query;
        }
    }
}
