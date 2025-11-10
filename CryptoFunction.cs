using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Newtonsoft.Json;

public class CryptoFunction
{
    private static readonly HttpClient client = new HttpClient();

    [Function("GetTopCryptos")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Function, "get", "post")] HttpRequestData req)
    {
        var lista = await GetSelectedCryptos();

        var response = req.CreateResponse(HttpStatusCode.OK);
        await response.WriteAsJsonAsync(lista);
        return response;
    }

    public static async Task<List<string>> GetSelectedCryptos()
    {
        var symbols = new List<(string Symbol, string Nome)>
        {
            ("BTCUSDT", "Bitcoin"),
            ("ETHUSDT", "Ethereum"),
            ("XRPUSDT", "XRP"),
            ("SOLUSDT", "Solana"),
            ("DOGEUSDT", "Dogecoin"),
            ("ADAUSDT", "Cardano"),
            ("LINKUSDT", "Chainlink"),
            ("DOTUSDT", "Polkadot"),
            ("UNIUSDT", "Uniswap"),
            ("LTCUSDT", "Litecoin"),
            ("MATICUSDT", "Polygon"),
            ("JUPUSDT", "Júpiter")
        };

        var lista = new List<string>();

        foreach (var (symbol, nome) in symbols)
        {
            try
            {
                string url = $"https://api.binance.com/api/v3/ticker/price?symbol={symbol}";
                var response = await client.GetStringAsync(url);
                var dados = JsonConvert.DeserializeObject<dynamic>(response);

                if (dados != null)
                {
                    var price = dados.price?.ToString();
                    lista.Add(nome);
                    lista.Add(price ?? "N/A");
                }
                else
                {
                    lista.Add(nome);
                    lista.Add("N/A");
                }
            }
            catch
            {
                lista.Add(nome);
                lista.Add("N/A");
            }
        }

        return lista;
    }
}