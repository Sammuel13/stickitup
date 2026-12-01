using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace StickItUp.Models;

public partial class ColorPalette : ObservableObject
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [ObservableProperty]
    private string name = "New Palette";

    public ObservableCollection<NoteColor> Colors { get; set; } = new();
}