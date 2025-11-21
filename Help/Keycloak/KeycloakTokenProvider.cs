using System.Text.Json;

namespace wsConvenios.Help.Keycloak
{
    public class KeycloakTokenProvider : IKeycloakTokenProvider
    {
        private readonly IHttpClientFactory _httpFactory;
        private readonly IConfiguration _config;

        public KeycloakTokenProvider(IHttpClientFactory httpFactory, IConfiguration config)
        {
            _httpFactory = httpFactory;
            _config = config;
        }

        public async Task<string> GetAdminTokenAsync()
        {
            var kc = _config.GetSection("Keycloak");
            var client = _httpFactory.CreateClient();
            var form = new Dictionary<string, string>
            {
                ["grant_type"] = "client_credentials",
                ["client_id"] = kc["AdminCliId"]!,
                ["client_secret"] = kc["AdminSecret"]!
            };

            var resp = await client.PostAsync(
                $"{kc["Url"]}/realms/{kc["Realm"]}/protocol/openid-connect/token",
                new FormUrlEncodedContent(form)
            );
            resp.EnsureSuccessStatusCode();

            using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
            return doc.RootElement.GetProperty("access_token").GetString()!;
        }
    }
}
