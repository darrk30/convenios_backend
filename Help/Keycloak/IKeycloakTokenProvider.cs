namespace wsConvenios.Help.Keycloak
{
    public interface IKeycloakTokenProvider
    {
        /// <summary>Obtiene un access_token admin vía client_credentials.</summary>
        Task<string> GetAdminTokenAsync();
    }
}
