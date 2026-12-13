using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Pogoda.Models;

namespace Pogoda.ViewModels;

public partial class ZnaczenieViewModel : ObservableObject, IQueryAttributable
{
    public ObservableCollection<Ocena> Oceny { get; } = new();

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("Oceny", out var obiekt) && obiekt is IEnumerable<Ocena> oceny)
        {
            Oceny.Clear();
            foreach (var o in oceny)
                Oceny.Add(o);
        }
    }
}
