using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using ProgramaçãoWeb.Models;

namespace ProgramaçãoWeb.Services
{
    // Esta classe resolve o erro do "resultado.Sucesso"
    public class RespostaLogin
    {
        public bool Sucesso { get; set; }
        public string Mensagem { get; set; }
    }

    public class AutenticacaoService
    {
        private static readonly HttpClient client = new HttpClient();

        public async Task<RespostaLogin> ValidarLoginComDetalhes(Usuario usuario)
        {
            // COLOQUE O IP DO SEU COLEGA AQUI
            string url = "http://172.16.78.56:3000/login";

            try
            {
                var json = JsonConvert.SerializeObject(usuario);
                var conteudo = new StringContent(json, Encoding.UTF8, "application/json");

                var resposta = await client.PostAsync(url, conteudo);
                string corpoResposta = await resposta.Content.ReadAsStringAsync();

                if (resposta.IsSuccessStatusCode)
                {
                    return new RespostaLogin { Sucesso = true, Mensagem = "OK" };
                }
                else
                {
                    // Isso vai nos dizer se o erro foi 401, 404, 500, etc.
                    return new RespostaLogin
                    {
                        Sucesso = false,
                        Mensagem = $"Status: {resposta.StatusCode} - Servidor diz: {corpoResposta}"
                    };
                }
            }
            catch (Exception ex)
            {
                return new RespostaLogin { Sucesso = false, Mensagem = "Erro de conexão: " + ex.Message };
            }
        }
    }
}