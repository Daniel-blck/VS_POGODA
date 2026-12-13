using System.Text.Json.Serialization;

namespace Pogoda.Models;

// odpowiedź: {"current": {"time": "2026-12-13T23:00", "pm10": 16.9, "pm2_5": 14.6, "european_aqi": 39, "uv_index": 0.00}, ...}
public record OdpowiedzPowietrze(
    [property: JsonPropertyName("current")] PowietrzeTeraz Teraz);

public record PowietrzeTeraz(
    [property: JsonPropertyName("time")] string? Czas,
    [property: JsonPropertyName("pm10")] double? Pm10,
    [property: JsonPropertyName("pm2_5")] double? Pm25,
    [property: JsonPropertyName("european_aqi")] int? IndeksEuropejski,
    [property: JsonPropertyName("uv_index")] double? Uv);
