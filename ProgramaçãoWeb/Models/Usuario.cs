using Newtonsoft.Json;

namespace ProgramaçãoWeb.Models
{
    public class Usuario
    {
        [JsonProperty("login")] // Isso faz o C# enviar "login" em minúsculo
        public string Login { get; set; }

        [JsonProperty("senha")] // Isso faz o C# enviar "senha" em minúsculo
        public string Senha { get; set; }
    }
}