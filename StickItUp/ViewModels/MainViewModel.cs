using CommunityToolkit.Mvvm.ComponentModel;
using StickItUp.Services;

namespace StickItUp.ViewModels;

public partial class MainViewModel : ObservableObject
{
    public string WindowTitle => "StickItUp";

    public NoteManager NoteManager { get; } = new();

    public PaletteManager PaletteManager { get; } = new();
}