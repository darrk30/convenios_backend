using DAL.Contexts;
using DAL.Interfaces;

using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories
{
    public class CoordinadorExternoDA: ICoordinadorExternoDA
    {
        public async Task<CoordinadorExternoBE> guardar(AcuerdosContext acuerdosContext, CoordinadorExternoBE coordinadorExterno)
        {
            await acuerdosContext.coordinadorExterno.AddAsync(coordinadorExterno);
            await acuerdosContext.SaveChangesAsync();
            return coordinadorExterno;
        }
    }
}
