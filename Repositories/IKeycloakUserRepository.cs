namespace wsConvenios.Repositories
{
    public interface IKeycloakUserRepository
    {
        Task AssignClientRoleAsync(string username, string clientId, string roleName);
        Task RemoveClientRoleAsync(string username, string clientId, string roleName);
    }
}
