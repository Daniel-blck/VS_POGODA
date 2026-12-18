# Pogoda — Środowisko w Krakowie

Aplikacja .NET MAUI, która pobiera bieżącą pogodę i jakość powietrza w Krakowie z publicznego API [Open-Meteo](https://open-meteo.com/) i wyjaśnia mieszkańcowi, co te wartości znaczą: porównuje je z normami i daje radę.

Projekt zespołowy w ramach zadania „środowisko i miasto”.

## Ekrany

### Ekran główny — „Środowisko w Krakowie”

| Wskaźnik | Jednostka | Znaczenie |
|---|---|---|
| Temperatura | °C | temperatura powietrza 2 m nad ziemią |
| Wiatr | km/h | prędkość wiatru 10 m nad ziemią |
| PM10 | µg/m³ | pył zawieszony do 10 µm |
| PM2.5 | µg/m³ | drobny pył do 2,5 µm |
| Indeks europejski | — | europejski indeks jakości powietrza (EAQI), im wyżej, tym gorzej |
| Indeks UV | — | siła promieniowania UV |
| Pomiar | data i godzina | czas danych pogodowych |

Każda wartość ma kolor według progu: **zielony** — dobrze, **pomarańczowy** — uwaga, **czerwony** — próg przekroczony, **szary** — brak danych.

Dane pobierają się przy wejściu na stronę i po kliknięciu **Odśwież**. W trakcie pobierania kręci się wskaźnik ładowania, a przycisk jest nieaktywny.

### „Co to znaczy?”

Dla każdego z 6 wskaźników karta z:
- aktualną wartością,
- progiem, z którym ją porównano,
- radą dla mieszkańca,
- źródłem progu.

## Progi

Wszystkie progi są w jednym pliku: `Pogoda/Models/Progi.cs`.

| Wskaźnik | Zielony | Pomarańczowy | Czerwony | Źródło |
|---|---|---|---|---|
| PM10 | ≤ 25 | > 25 i ≤ 50 | > 50 µg/m³ | Dyrektywa 2008/50/WE, GIOŚ |
| PM2.5 | ≤ 15 | > 15 i ≤ 25 | > 25 µg/m³ | WHO 2021 |
| Indeks europejski | ≤ 40 | > 40 i ≤ 60 | > 60 | Europejska Agencja Środowiska |
| UV | < 3 | ≥ 3 i < 6 | ≥ 6 | WHO, skala UV |
| Temperatura | > 0 i < 30 °C | ≤ 0 °C | ≤ −15 °C lub ≥ 30 °C | IMGW |
| Wiatr | < 30 km/h | ≥ 30 i < 54 km/h | ≥ 54 km/h | IMGW |

## Obsługa błędów

| Sytuacja | Komunikat |
|---|---|
| Brak internetu (sprawdzane przed zapytaniem) | „Brak internetu. Sprawdź połączenie i spróbuj ponownie.” |
| Błąd serwera lub brak połączenia (`HttpRequestException`) | „Nie udało się połączyć z serwerem albo serwer odpowiedział błędem. Spróbuj później.” |
| Odpowiedź dłuższa niż 10 s (`TaskCanceledException`) | „Serwer odpowiada zbyt długo (ponad 10 s). Spróbuj ponownie.” |
| Zły format danych (`JsonException`) | „Serwer zwrócił dane w nieoczekiwanym formacie.” |
| Puste dane | „Serwer zwrócił puste dane. Spróbuj za chwilę.” |
| Brak pojedynczej wartości | „…: brak danych” (szary kolor) |

## API

Klucz API nie jest potrzebny.

- Pogoda: `https://api.open-meteo.com/v1/forecast?latitude=50.06&longitude=19.94&current=temperature_2m,wind_speed_10m&timezone=Europe/Warsaw`
- Powietrze: `https://air-quality-api.open-meteo.com/v1/air-quality?latitude=50.06&longitude=19.94&current=pm10,pm2_5,european_aqi,uv_index&timezone=Europe/Warsaw`

## Struktura projektu

```
Pogoda/
├── Services/
│   ├── PogodaSerwis.cs          # zapytanie o pogodę (HttpClient, timeout 10 s)
│   └── PowietrzeSerwis.cs       # zapytanie o jakość powietrza
├── Models/
│   ├── OdpowiedzPogoda.cs       # rekordy pod JSON pogody
│   ├── OdpowiedzPowietrze.cs    # rekordy pod JSON powietrza
│   └── Progi.cs                 # progi, rady, źródła i kolory
├── ViewModels/
│   ├── PogodaViewModel.cs       # pobieranie, błędy, kolory, przejście do „co to znaczy”
│   └── ZnaczenieViewModel.cs    # odbiera listę ocen dla drugiej strony
├── MainPage.xaml                # ekran główny
├── ZnaczeniePage.xaml           # strona „Co to znaczy?”
├── AppShell.xaml(.cs)           # nawigacja, rejestracja trasy ZnaczeniePage
└── MauiProgram.cs               # rejestracja serwisów, ViewModeli i stron
```

Wzorzec MVVM z pakietem CommunityToolkit.Mvvm (`[ObservableProperty]`, `[RelayCommand]`).

## Uruchomienie

Wymagania: Visual Studio 2022 z obciążeniem **.NET Multi-platform App UI (MAUI)**, .NET 9 SDK.

**Visual Studio:** otwórz `Pogoda.sln`, wybierz **Windows Machine** i naciśnij **F5**.

**Terminal (Windows):**

```powershell
cd Pogoda
dotnet build -t:Run -f net9.0-windows10.0.19041.0
```

Projekt można też uruchomić na Androidzie, iOS i Mac Catalyst.

## Zespół

- Klymenko
- Havrosh Lubomyr
