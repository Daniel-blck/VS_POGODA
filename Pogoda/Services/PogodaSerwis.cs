using System.Net.Http.Json;
using Pogoda.Models;

namespace Pogoda.Services;

public class PogodaSerwis
{
    private readonly HttpClient _http = new()
    {
        BaseAddress = new Uri("https://api.open-meteo.com/"),
        Timeout = TimeSpan.FromSeconds(10),
    };

    public Task<OdpowiedzPogoda?> PobierzAsync() =>
        _http.GetFromJsonAsync<OdpowiedzPogoda>(
            "v1/forecast?latitude=50.06&longitude=19.94&current=temperature_2m,wind_speed_10m&timezone=Europe/Warsaw");
}
