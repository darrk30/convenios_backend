using Newtonsoft.Json;

namespace wsConvenios.Help
{
    public class KeycloakRoles
    {
        [JsonProperty("app-convenios-prod")]   //this one changed
        public required GenericRoles appConvenioRoles { get; set; }
        public GenericRoles account { get; set; }
    }
}
