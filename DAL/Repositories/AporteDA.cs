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
    public class AporteDA: IAporteDA
    {
        public async Task<AporteBE> guardar(AcuerdosContext acuerdosContext, AporteBE aporte)
        {
            await acuerdosContext.aporte.AddAsync(aporte);
            await acuerdosContext.SaveChangesAsync();
            return aporte;
        }
    }
}
