using System.Text.Json.Serialization;

namespace Pogoda.Models;

// odpowiedź: {"current": {"time": "2026-12-04T09:15", "temperature_2m": 0.0, "wind_speed_10m": 8.3}, ...}
public record OdpowiedzPogoda(
    [property: JsonPropertyName("current")] PogodaTeraz Teraz);

public record PogodaTeraz(
    [property: JsonPropertyName("time")] string? Czas,
    [property: JsonPropertyName("temperature_2m")] double? Temperatura,
    [property: JsonPropertyName("wind_speed_10m")] double? Wiatr);
