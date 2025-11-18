using wsConvenios.Entities;

namespace wsConvenios.Repositories
{
    public interface INotificacionRepository
    {
        Task insertToNotificationesTable();
        Task<IEnumerable<NotificacionEntity>> GetAllUnsentNotifications();
        Task<IEnumerable<NotificacionEntity>> UpdateAsync(IEnumerable<NotificacionEntity> entidades);
        Task<IEnumerable<NotificacionEntity>> GetAllByIdConvenioAsync(int ideConvenio);
        Task DeleteByIdConvenioAsync(int ideConvenio);
    }
}
