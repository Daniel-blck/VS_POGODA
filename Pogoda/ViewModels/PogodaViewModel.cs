using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Pogoda.Services;

namespace Pogoda.ViewModels;

public partial class PogodaViewModel : ObservableObject
{
    private readonly PogodaSerwis _serwis;

    public PogodaViewModel(PogodaSerwis serwis) => _serwis = serwis;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(OdswiezCommand))]
    private bool _isBusy;

    [ObservableProperty]
    private double? _temperatura;

    [ObservableProperty]
    private double? _wiatr;

    [ObservableProperty]
    private string? _czas;

    [RelayCommand(CanExecute = nameof(MoznaPobrac))]
    private async Task Odswiez()
    {
        IsBusy = true;
        try
        {
            var dane = await _serwis.PobierzAsync();
            Temperatura = dane?.Teraz.Temperatura;
            Wiatr = dane?.Teraz.Wiatr;
            Czas = dane?.Teraz.Czas;
        }
        finally
        {
            IsBusy = false;          // wykona się zawsze, także po błędzie
        }
    }

    private bool MoznaPobrac() => !IsBusy;
}
