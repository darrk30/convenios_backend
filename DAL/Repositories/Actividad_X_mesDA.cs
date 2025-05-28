//using DAL.Contexts;
//using Entities;
//using Microsoft.EntityFrameworkCore;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace DAL.Repositories
//{
//    public class Actividad_X_mesDA: IActividad_X_mesDA
//    {
//        public async Task<List<int>> getMonthsByActividadId(AcuerdosContext acuerdosContext, int actividadId)
//        {
//            var query = (from actividad_X_Mes in acuerdosContext.actividad_X_Mes
//                         where actividad_X_Mes.actividadId == actividadId && actividad_X_Mes.valido
//                         select actividad_X_Mes.mes
//                         ).ToListAsync();
//            return await query;
//        }

//    }
//}
