using MauiAppTempoAgora.Models;
using Newtonsoft.Json.Linq;

namespace MauiAppTempoAgora.Services
{
    public class DataService
    {
        public static async Task<Tempo?> GetPrevisao(string cidade)
        {
            Tempo t = null;

            string chave = "6e6b0de5e64f6a34af1df4249853c488"; // Chave de acesso da API OpenWeather
            // Monta a URL da requisição com cidade, unidade métrica e chave
            string url = $"https://api.openweathermap.org/data/2.5/weather?" +
                         $"q={cidade}&units=metric&appid={chave}&lang=pt_br"; //Dados traduzidos para o português do BrasiL

            try
            {
                using (HttpClient client = new HttpClient()) // Cria o cliente HTTP para consumir a API
                {
                    HttpResponseMessage resp = await client.GetAsync(url);

                    if (resp.IsSuccessStatusCode) // Se a resposta foi bem-sucedida (status 200)
                    {
                        string json = await resp.Content.ReadAsStringAsync(); // Lê o conteúdo JSON retornado

                        var rascunho = JObject.Parse(json); // Converte o JSON em objeto manipulável

                        DateTime time = new();
                        // DateTime sunrise = time.AddSeconds((double)rascunho["sys"]["sunrise"]).ToLocalTime();
                        // DateTime sunset = time.AddSeconds((double)rascunho["sys"]["sunset"]).ToLocalTime();

                        // O OpenWeather retorna sunrise/sunset como Unix Time (segundos desde 01/01/1970)
                        // Usei DateTimeOffset.FromUnixTimeSeconds para converter corretamente
                        // Depois chamei .LocalDateTime para ajustar ao fuso horário local
                        DateTime sunrise = DateTimeOffset.FromUnixTimeSeconds((long)rascunho["sys"]["sunrise"]).LocalDateTime;
                        DateTime sunset = DateTimeOffset.FromUnixTimeSeconds((long)rascunho["sys"]["sunset"]).LocalDateTime;


                        t = new() // Preenche o objeto Tempo com os dados da previsão
                        {
                            lat = (double)rascunho["coord"]["lat"], // Latitude da cidade
                            lon = (double)rascunho["coord"]["lon"], // Longitude da cidade
                            description = (string)rascunho["weather"][0]["description"], // Descrição detalhada do clima
                            main = (string)rascunho["weather"][0]["main"], // Condição principal (ex.: Clear, Rain)
                            temp_min = (double)rascunho["main"]["temp_min"], // Temperatura mínima
                            temp_max = (double)rascunho["main"]["temp_max"], // Temperatura máxima
                            speed = (double)rascunho["wind"]["speed"], // Velocidade do vento
                            visibility = (int)rascunho["visibility"], // Visibilidade em metros
                            sunrise = sunrise.ToString(), // Horário do nascer do sol
                            sunset = sunset.ToString(), // Horário do pôr do sol
                        }; // Fecha o objeto do Tempo.
                    } // Fecha o "IF" se o status do servidor foi de sucesso.
                    else if (resp.StatusCode == System.Net.HttpStatusCode.NotFound)
                    {
                        throw new Exception("Cidade não encontrada. Verifique o nome digitado."); // Cidade não encontrada
                    }
                    else
                    {
                        throw new Exception($"Erro na requisição: {resp.StatusCode}"); // Outros erros da API
                    }
                }
            } // Fecha o laço using
            catch (HttpRequestException)
            {
                throw new Exception("Sem conexão com a internet. Verifique sua rede."); // Sem conexão com a internet
            }

            return t;
        }
    }
}
