using wsConvenios.Context;
using wsConvenios.Entities;
using Microsoft.EntityFrameworkCore;

namespace wsConvenios.Repositories
{
    public class NotificacionRepository : INotificacionRepository
    {
        private readonly ApplicationDbContext _context;
        public NotificacionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task insertToNotificationesTable()
        {
            var rowsModified = _context.Database.ExecuteSql($"EXEC [dbo].[INSERTAR_NOTIFICACIONES_VENCIMIENTO_CONVENIO] {90}");
        }
        public async Task<IEnumerable<NotificacionEntity>> GetAllUnsentNotifications()
        {
            return await _context.NotificacionEntity.Where(n => (n.ideEstado == 1) && (!n.fueEnviado))
                                                    .Include(n => n.convenio)
                                                        .ThenInclude(c => c.contrapartes
                                                        .Where(contr => contr.ideEstado == 1))
                                                            .ThenInclude(contr => contr.institucion)
                                                    .Include(n => n.personaANotificar)
                                                    .Include(n => n.oficina)
                                                    .OrderBy(p => p.idePersona)
                                                    .ToListAsync();
        }
        public async Task<IEnumerable<NotificacionEntity>> UpdateAsync(IEnumerable<NotificacionEntity> entidades)
        {
            _context.NotificacionEntity.UpdateRange(entidades);
            await _context.SaveChangesAsync();
            return entidades;
        }

        public async Task<IEnumerable<NotificacionEntity>> GetAllByIdConvenioAsync(int ideConvenio)
        {
            return await _context.NotificacionEntity.Where(x => x.ideConvenio == ideConvenio && x.ideEstado == 1)
                                                    .OrderBy(p => p.ideNotificacion)
                                                    .ToListAsync();
        }

        public async Task DeleteByIdConvenioAsync(int ideConvenio)
        {
            var notificaciones = (await GetAllByIdConvenioAsync(ideConvenio)).ToList();
            notificaciones.ForEach((n) => n.ideEstado = 0);

            _context.NotificacionEntity.UpdateRange(notificaciones);
            await _context.SaveChangesAsync();
        }
    }
}
