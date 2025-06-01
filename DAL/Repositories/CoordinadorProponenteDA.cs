using DAL.Contexts;
using DAL.Interfaces;

using Entities;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class CoordinadorProponenteDA: ICoordinadorProponenteDA
    {
        public async Task<CoordinadorProponenteBE> guardarCoordinadorProponente(AcuerdosContext acuerdosContext, CoordinadorProponenteBE coordinador)
        {
            await acuerdosContext.coordinadorProponente.AddAsync(coordinador);
            await acuerdosContext.SaveChangesAsync();
            return coordinador;
        }
        public async Task eliminarCoordinadoresProponentesByAcuerdoId(AcuerdosContext acuerdosContext, int acuerdoId)
        {
            var coordinadores = from proponente in acuerdosContext.proponente
                                join coordinador in acuerdosContext.coordinadorProponente
                                on proponente.id equals coordinador.proponenteId                                
                                where proponente.acuerdoId == acuerdoId
                                select coordinador;

            acuerdosContext.RemoveRange(coordinadores);
            await acuerdosContext.SaveChangesAsync();
        }

        public async Task<List<CoordinadorProponenteBE>> getCoordinadoresProponentesByAcuerdoId(AcuerdosContext acuerdosContext, int acuerdoId)
        {
            var coordinadores = from proponente in acuerdosContext.proponente
                              join coordinador in acuerdosContext.coordinadorProponente
                              on proponente.id equals coordinador.proponenteId
                              where coordinador.valido && proponente.acuerdoId == acuerdoId
                              select coordinador;
            return await coordinadores.ToListAsync();
        }
    }
}
