using DAL.Contexts;
using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IIntegrante_X_AcuerdoDA
    {
        Task<List<Integrante_X_AcuerdoBE>> guardar(AcuerdosContext acuerdosContext, List<Integrante_X_AcuerdoBE> integrante_X_acuerdo);
    }
}
