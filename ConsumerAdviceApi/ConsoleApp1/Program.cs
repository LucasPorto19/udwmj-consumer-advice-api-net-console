using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text.Json;

namespace ConsumerAdviceApi
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Iniciando requisição para obter dados de um conselho:");

            string url = "https://api.adviceslip.com/advice";

            using (HttpClient client = new HttpClient())
            {
                try
                {
                    HttpResponseMessage response = await client.GetAsync(url);
                    response.EnsureSuccessStatusCode();

                    string responseBody = await response.Content.ReadAsStringAsync();

                    // Extrair o conselho do JSON
                    using (JsonDocument doc = JsonDocument.Parse(responseBody))
                    {
                        JsonElement root = doc.RootElement;
                        string advice = root.GetProperty("slip").GetProperty("advice").GetString();

                        Console.WriteLine("\nConselho de Hoje:");
                        Console.WriteLine(advice);
                    }
                }
                catch (HttpRequestException e)
                {
                    Console.WriteLine("\nErro ao acessar a API:");
                    Console.WriteLine(e.Message);
                }
            }
        }
    }
}
