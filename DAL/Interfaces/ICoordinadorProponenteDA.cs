using DAL.Contexts;
using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface ICoordinadorProponenteDA
    {
        Task<CoordinadorProponenteBE> guardarCoordinadorProponente(AcuerdosContext acuerdosContext, CoordinadorProponenteBE coordinador);
        Task eliminarCoordinadoresProponentesByAcuerdoId(AcuerdosContext acuerdosContext, int acuerdoId);
        Task<List<CoordinadorProponenteBE>> getCoordinadoresProponentesByAcuerdoId(AcuerdosContext acuerdosContext, int acuerdoId);
    }
}
