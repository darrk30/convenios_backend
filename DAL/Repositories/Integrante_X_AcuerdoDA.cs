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
    public class Integrante_X_AcuerdoDA: IIntegrante_X_AcuerdoDA
    {
        public async Task<List<Integrante_X_AcuerdoBE>> guardar(AcuerdosContext acuerdosContext, List<Integrante_X_AcuerdoBE> integrante_X_acuerdo)
        {
            await acuerdosContext.integrante_X_Acuerdo.AddRangeAsync(integrante_X_acuerdo);
            await acuerdosContext.SaveChangesAsync();
            return integrante_X_acuerdo;
        }
    }
}
