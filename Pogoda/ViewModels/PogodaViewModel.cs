using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Pogoda.Models;
using Pogoda.Services;

namespace Pogoda.ViewModels;

public partial class PogodaViewModel : ObservableObject
{
    private readonly PogodaSerwis _serwis;
    private readonly PowietrzeSerwis _powietrzeSerwis;

    public PogodaViewModel(PogodaSerwis serwis, PowietrzeSerwis powietrzeSerwis)
    {
        _serwis = serwis;
        _powietrzeSerwis = powietrzeSerwis;
    }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(OdswiezCommand))]
    private bool _isBusy;

    [ObservableProperty]
    private double? _temperatura;

    [ObservableProperty]
    private double? _wiatr;

    [ObservableProperty]
    private string? _czas;

    [ObservableProperty]
    private double? _pm10;

    [ObservableProperty]
    private double? _pm25;

    [ObservableProperty]
    private int? _indeksEuropejski;

    [ObservableProperty]
    private double? _uv;

    // Kolory według progów (Część B: kolor według progu)
    [ObservableProperty]
    private Color _kolorTemperatury = Colors.Gray;

    [ObservableProperty]
    private Color _kolorWiatru = Colors.Gray;

    [ObservableProperty]
    private Color _kolorPm10 = Colors.Gray;

    [ObservableProperty]
    private Color _kolorPm25 = Colors.Gray;

    [ObservableProperty]
    private Color _kolorAqi = Colors.Gray;

    [ObservableProperty]
    private Color _kolorUv = Colors.Gray;

    // Komunikat o błędzie, pusty gdy wszystko w porządku
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(JestKomunikat))]
    private string? _komunikat;

    public bool JestKomunikat => !string.IsNullOrEmpty(Komunikat);

    [RelayCommand(CanExecute = nameof(MoznaPobrac))]
    private async Task Odswiez()
    {
        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            Komunikat = "Brak internetu. Sprawdź połączenie i spróbuj ponownie.";
            return;
        }

        IsBusy = true;
        Komunikat = null;
        try
        {
            var zadaniePogoda = _serwis.PobierzAsync();
            var zadaniePowietrze = _powietrzeSerwis.PobierzAsync();
            var pogoda = await zadaniePogoda;
            var powietrze = await zadaniePowietrze;

            if (pogoda?.Teraz is null || powietrze?.Teraz is null)
            {
                Komunikat = "Serwer zwrócił puste dane. Spróbuj za chwilę.";
                return;
            }

            Temperatura = pogoda.Teraz.Temperatura;
            Wiatr = pogoda.Teraz.Wiatr;
            Czas = pogoda.Teraz.Czas?.Replace('T', ' ');

            Pm10 = powietrze.Teraz.Pm10;
            Pm25 = powietrze.Teraz.Pm25;
            IndeksEuropejski = powietrze.Teraz.IndeksEuropejski;
            Uv = powietrze.Teraz.Uv;

            KolorTemperatury = Progi.OcenTemperature(Temperatura).Kolor;
            KolorWiatru = Progi.OcenWiatr(Wiatr).Kolor;
            KolorPm10 = Progi.OcenPm10(Pm10).Kolor;
            KolorPm25 = Progi.OcenPm25(Pm25).Kolor;
            KolorAqi = Progi.OcenAqi(IndeksEuropejski).Kolor;
            KolorUv = Progi.OcenUv(Uv).Kolor;
        }
        catch (HttpRequestException)
        {
            Komunikat = "Nie udało się połączyć z serwerem albo serwer odpowiedział błędem. Spróbuj później.";
        }
        catch (TaskCanceledException)
        {
            Komunikat = "Serwer odpowiada zbyt długo (ponad 10 s). Spróbuj ponownie.";
        }
        catch (JsonException)
        {
            Komunikat = "Serwer zwrócił dane w nieoczekiwanym formacie.";
        }
        finally
        {
            IsBusy = false;          // wykona się zawsze, także po błędzie
        }
    }

    private bool MoznaPobrac() => !IsBusy;

    // Przejście na stronę „co to znaczy”: porównanie z progiem i rada
    [RelayCommand]
    private async Task CoToZnaczy()
    {
        var oceny = new List<Ocena>
        {
            Progi.OcenPm10(Pm10),
            Progi.OcenPm25(Pm25),
            Progi.OcenAqi(IndeksEuropejski),
            Progi.OcenUv(Uv),
            Progi.OcenTemperature(Temperatura),
            Progi.OcenWiatr(Wiatr),
        };

        await Shell.Current.GoToAsync(nameof(ZnaczeniePage), new Dictionary<string, object>
        {
            ["Oceny"] = oceny,
        });
    }
}
