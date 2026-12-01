using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StickItUp.Services;

namespace StickItUp.ViewModels;

public partial class MainViewModel : ObservableObject
{
    public string WindowTitle => "StickItUp";

    public NoteManager NoteManager { get; } = new();

    public PaletteManager PaletteManager { get; } = new();

    public MainViewModel()
    {
        NoteManager.DefaultColor = PaletteManager.SelectedColor;

        PaletteManager.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(PaletteManager.SelectedColor))
            {
                NoteManager.DefaultColor = PaletteManager.SelectedColor;
            }
        };
    }

    [RelayCommand]
    private void ApplySelectedColorToNote()
    {
        if (NoteManager.SelectedNote == null ||
            PaletteManager.SelectedColor == null)
            return;

        NoteManager.SelectedNote.Color = PaletteManager.SelectedColor;
    }
}