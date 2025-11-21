using System.Net.Http.Headers;
using System.Net;
using System.Text.Json;
using System.Text;
using wsConvenios.Help.Keycloak;
using PdfSharp.Pdf.Content.Objects;

namespace wsConvenios.Repositories
{
    public class KeycloakUserRepository : IKeycloakUserRepository
    {
        private readonly IHttpClientFactory _httpFactory;
        private readonly IConfiguration _config;
        private readonly IKeycloakTokenProvider _tokenProv;

        public KeycloakUserRepository(
            IHttpClientFactory httpFactory,
            IConfiguration config,
            IKeycloakTokenProvider tokenProv
        )
        {
            _httpFactory = httpFactory;
            _config = config;
            _tokenProv = tokenProv;
        }        

        public async Task AssignClientRoleAsync(string username, string clientId, string roleName)
        {
            var token = await _tokenProv.GetAdminTokenAsync();
            var client = _httpFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var realm = _config["Keycloak:Realm"];
            var baseUrl = $"{_config["Keycloak:Url"]}/admin/realms/{realm}";

            // 0) Obtener Id del usuario
            var checkUrl = $"{_config["Keycloak:Url"]}/admin/realms/{realm}/users?username={username}";
            var checkResp = await client.GetAsync(checkUrl);

            if (!checkResp.IsSuccessStatusCode)
                throw new ApplicationException($"Error al buscar usuario: {checkResp.StatusCode}");

            var body = await checkResp.Content.ReadAsStringAsync();
            var existingUsers = JsonSerializer.Deserialize<List<JsonElement>>(body);

            if (existingUsers == null || existingUsers.Count == 0) {
                throw new ApplicationException($"El usuario con username: {username} no pudo ser encontrado.");
            }

            var existingUser = existingUsers.First();
            var userId = existingUser.GetProperty("id").GetString();

            // 1) Obtener UUID del cliente
            var clientsResp = await client.GetAsync($"{baseUrl}/clients?clientId={clientId}");
            clientsResp.EnsureSuccessStatusCode();
            var clientsJson = JsonSerializer.Deserialize<List<JsonElement>>(
                await clientsResp.Content.ReadAsStringAsync(),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );
            if (clientsJson == null || clientsJson.Count == 0)
                throw new Exception($"Cliente '{clientId}' no encontrado en Keycloak.");
            var clientUuid = clientsJson[0].GetProperty("id").GetString()!;

            // 2) Obtener definición del rol
            var roleUrl = $"{baseUrl}/clients/{clientUuid}/roles/{roleName}";
            var roleResp = await client.GetAsync(roleUrl);

            //var roleResp = await client.GetAsync($"{baseUrl}/clients/{clientUuid}/roles/{roleName}");

            if (roleResp.StatusCode == HttpStatusCode.NotFound)
            {
                throw new Exception($"El rol '{roleName}' no existe en el cliente '{clientId}' (UUID: {clientUuid}). URL: {roleUrl}");
            }

            roleResp.EnsureSuccessStatusCode();
            var roleJson = JsonSerializer.Deserialize<JsonElement>(
                await roleResp.Content.ReadAsStringAsync(),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );
            var roleId = roleJson.GetProperty("id").GetString()!;
            var roleNm = roleJson.GetProperty("name").GetString()!;

            // 3) Asignar rol al usuario
            var payload = new[] {
                new {
                    id         = roleId,
                    name       = roleNm,
                    clientRole = true
                }
            };
            var content = new StringContent(
                JsonSerializer.Serialize(payload),
                Encoding.UTF8,
                "application/json"
            );
            var assignResp = await client.PostAsync(
                $"{baseUrl}/users/{userId}/role-mappings/clients/{clientUuid}",
                content
            );
            assignResp.EnsureSuccessStatusCode();        
        }

        public async Task RemoveClientRoleAsync(string username, string clientId, string roleName)
        {
            var token = await _tokenProv.GetAdminTokenAsync();
            var client = _httpFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var realm = _config["Keycloak:Realm"];
            var baseUrl = $"{_config["Keycloak:Url"]}/admin/realms/{realm}";

            // 0) Obtener Id del usuario
            var checkUrl = $"{_config["Keycloak:Url"]}/admin/realms/{realm}/users?username={username}";
            var checkResp = await client.GetAsync(checkUrl);

            if (!checkResp.IsSuccessStatusCode)
                throw new ApplicationException($"Error al buscar usuario: {checkResp.StatusCode}");

            var body = await checkResp.Content.ReadAsStringAsync();
            var existingUsers = JsonSerializer.Deserialize<List<JsonElement>>(body);

            if (existingUsers == null || existingUsers.Count == 0)
            {
                throw new ApplicationException($"El usuario con username: {username} no pudo ser encontrado.");
            }

            var existingUser = existingUsers.First();
            var userId = existingUser.GetProperty("id").GetString();

            // 1) Obtener UUID del cliente
            var clientsResp = await client.GetAsync($"{baseUrl}/clients?clientId={clientId}");
            clientsResp.EnsureSuccessStatusCode();
            var clientsJson = JsonSerializer.Deserialize<List<JsonElement>>(
                await clientsResp.Content.ReadAsStringAsync(),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );
            if (clientsJson == null || clientsJson.Count == 0)
                throw new Exception($"Cliente '{clientId}' no encontrado en Keycloak.");
            var clientUuid = clientsJson[0].GetProperty("id").GetString()!;

            // 2) Obtener definición del rol
            var roleUrl = $"{baseUrl}/clients/{clientUuid}/roles/{roleName}";
            var roleResp = await client.GetAsync(roleUrl);

            if (roleResp.StatusCode == HttpStatusCode.NotFound)
                throw new Exception($"El rol '{roleName}' no existe en el cliente '{clientId}' (UUID: {clientUuid}). URL: {roleUrl}");

            roleResp.EnsureSuccessStatusCode();
            var roleJson = JsonSerializer.Deserialize<JsonElement>(
                await roleResp.Content.ReadAsStringAsync(),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );
            var roleId = roleJson.GetProperty("id").GetString()!;
            var roleNm = roleJson.GetProperty("name").GetString()!;

            // 3) Remover rol al usuario
            var payload = new[] {
                new {
                    id         = roleId,
                    name       = roleNm,
                    clientRole = true
                }
            };

            var content = new StringContent(
                JsonSerializer.Serialize(payload),
                Encoding.UTF8,
                "application/json"
            );

            var removeResp = await client.SendAsync(new HttpRequestMessage
            {
                Method = HttpMethod.Delete,
                RequestUri = new Uri($"{baseUrl}/users/{userId}/role-mappings/clients/{clientUuid}"),
                Content = content
            });

            if (!removeResp.IsSuccessStatusCode)
            {
                var errorBody = await removeResp.Content.ReadAsStringAsync();
                throw new Exception($"Error al remover rol '{roleName}' del usuario '{userId}': {removeResp.StatusCode} - {errorBody}");
            }
        }
    }
}
