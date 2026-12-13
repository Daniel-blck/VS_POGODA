namespace Pogoda.Models;

public enum Poziom { Brak, Dobry, Uwaga, Zly }

// Jeden wiersz strony „co to znaczy”: wartość, próg, rada i kolor.
public record Ocena(string Nazwa, string Wartosc, string Prog, string Rada, string Zrodlo, Poziom Poziom)
{
    public Color Kolor => Poziom switch
    {
        Poziom.Dobry => Colors.Green,
        Poziom.Uwaga => Colors.Orange,
        Poziom.Zly => Colors.Red,
        _ => Colors.Gray,
    };
}

// Wszystkie progi w jednym miejscu: łatwo je znaleźć, zmienić i pokazać źródło.
public static class Progi
{
    public const double Pm10Norma = 50;         // norma dobowa PL/UE, µg/m³
    public const double Pm25Wytyczna = 15;      // wytyczna dobowa WHO 2021, µg/m³
    public const double Pm25Wysoko = 25;
    public const double UvUmiarkowany = 3;      // skala WHO
    public const double UvWysoki = 6;
    public const double Upal = 30;              // próg ostrzeżeń IMGW, °C
    public const double Mroz = 0;
    public const double SilnyMroz = -15;
    public const double WiatrUwaga = 30;        // km/h
    public const double WiatrSilny = 54;        // 15 m/s, próg ostrzeżeń IMGW
    public const int AqiUmiarkowany = 40;       // Europejski indeks jakości powietrza
    public const int AqiZly = 60;

    private const string Brak = "Brak danych";

    public static Ocena OcenPm10(double? v) => v is null
        ? new("PM10", Brak, "", "", "", Poziom.Brak)
        : v > Pm10Norma
            ? new("PM10", $"{v:0.#} µg/m³", $"norma dobowa {Pm10Norma} µg/m³", "Powietrze zanieczyszczone: ogranicz spacery i nie wietrz mieszkania.", "Dyrektywa 2008/50/WE, GIOŚ", Poziom.Zly)
            : v > Pm10Norma / 2
                ? new("PM10", $"{v:0.#} µg/m³", $"norma dobowa {Pm10Norma} µg/m³", "W normie, ale osoby wrażliwe (astma, dzieci) niech ograniczą długi wysiłek na zewnątrz.", "Dyrektywa 2008/50/WE, GIOŚ", Poziom.Uwaga)
                : new("PM10", $"{v:0.#} µg/m³", $"norma dobowa {Pm10Norma} µg/m³", "Powietrze dobre: można spacerować i wietrzyć.", "Dyrektywa 2008/50/WE, GIOŚ", Poziom.Dobry);

    public static Ocena OcenPm25(double? v) => v is null
        ? new("PM2.5", Brak, "", "", "", Poziom.Brak)
        : v > Pm25Wysoko
            ? new("PM2.5", $"{v:0.#} µg/m³", $"wytyczna WHO {Pm25Wytyczna} µg/m³", "Dużo pyłu: zostań w domu, nie wietrz, rozważ oczyszczacz powietrza.", "WHO 2021", Poziom.Zly)
            : v > Pm25Wytyczna
                ? new("PM2.5", $"{v:0.#} µg/m³", $"wytyczna WHO {Pm25Wytyczna} µg/m³", "Powyżej wytycznej WHO: skróć aktywność na zewnątrz.", "WHO 2021", Poziom.Uwaga)
                : new("PM2.5", $"{v:0.#} µg/m³", $"wytyczna WHO {Pm25Wytyczna} µg/m³", "Poziom bezpieczny.", "WHO 2021", Poziom.Dobry);

    public static Ocena OcenAqi(int? v) => v is null
        ? new("Indeks europejski", Brak, "", "", "", Poziom.Brak)
        : v > AqiZly
            ? new("Indeks europejski", $"{v}", $"dobry do {AqiUmiarkowany}, zły od {AqiZly}", "Jakość powietrza zła: unikaj wysiłku na zewnątrz.", "Europejska Agencja Środowiska", Poziom.Zly)
            : v > AqiUmiarkowany
                ? new("Indeks europejski", $"{v}", $"dobry do {AqiUmiarkowany}, zły od {AqiZly}", "Umiarkowana jakość: osoby wrażliwe niech uważają.", "Europejska Agencja Środowiska", Poziom.Uwaga)
                : new("Indeks europejski", $"{v}", $"dobry do {AqiUmiarkowany}, zły od {AqiZly}", "Dobra jakość powietrza.", "Europejska Agencja Środowiska", Poziom.Dobry);

    public static Ocena OcenUv(double? v) => v is null
        ? new("Indeks UV", Brak, "", "", "", Poziom.Brak)
        : v >= UvWysoki
            ? new("Indeks UV", $"{v:0.#}", $"wysoki od {UvWysoki}", "Krem z filtrem, okulary, czapka; unikaj słońca w godz. 11–15.", "WHO, skala UV", Poziom.Zly)
            : v >= UvUmiarkowany
                ? new("Indeks UV", $"{v:0.#}", $"umiarkowany od {UvUmiarkowany}", "Przy dłuższym pobycie na słońcu użyj kremu z filtrem.", "WHO, skala UV", Poziom.Uwaga)
                : new("Indeks UV", $"{v:0.#}", $"niski poniżej {UvUmiarkowany}", "Ochrona przed słońcem niepotrzebna.", "WHO, skala UV", Poziom.Dobry);

    public static Ocena OcenTemperature(double? v) => v is null
        ? new("Temperatura", Brak, "", "", "", Poziom.Brak)
        : v >= Upal
            ? new("Temperatura", $"{v:0.#} °C", $"upał od {Upal} °C", "Upał: pij dużo wody, unikaj słońca w południe.", "IMGW, ostrzeżenia", Poziom.Zly)
            : v <= SilnyMroz
                ? new("Temperatura", $"{v:0.#} °C", $"silny mróz od {SilnyMroz} °C", "Silny mróz: ogranicz pobyt na zewnątrz, ubierz się warstwowo.", "IMGW, ostrzeżenia", Poziom.Zly)
                : v <= Mroz
                    ? new("Temperatura", $"{v:0.#} °C", $"mróz od {Mroz} °C", "Możliwa gołoledź: uważaj na chodnikach, ubierz się ciepło.", "IMGW", Poziom.Uwaga)
                    : new("Temperatura", $"{v:0.#} °C", $"między {Mroz} a {Upal} °C", "Temperatura bez zagrożeń.", "IMGW", Poziom.Dobry);

    public static Ocena OcenWiatr(double? v) => v is null
        ? new("Wiatr", Brak, "", "", "", Poziom.Brak)
        : v >= WiatrSilny
            ? new("Wiatr", $"{v:0.#} km/h", $"silny wiatr od {WiatrSilny} km/h", "Silny wiatr: omijaj drzewa i rusztowania, zabezpiecz rzeczy na balkonie.", "IMGW, ostrzeżenia", Poziom.Zly)
            : v >= WiatrUwaga
                ? new("Wiatr", $"{v:0.#} km/h", $"silny wiatr od {WiatrSilny} km/h", "Wietrznie: uważaj na rowerze.", "IMGW", Poziom.Uwaga)
                : new("Wiatr", $"{v:0.#} km/h", $"silny wiatr od {WiatrSilny} km/h", "Wiatr słaby, bez zagrożeń.", "IMGW", Poziom.Dobry);
}
