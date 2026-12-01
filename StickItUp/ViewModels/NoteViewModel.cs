using CommunityToolkit.Mvvm.ComponentModel;
using StickItUp.Models;
using System.Windows.Media;

namespace StickItUp.ViewModels;

public partial class NoteViewModel : ObservableObject
{
    public Guid Id { get; }

    [ObservableProperty]
    private string text;

    [ObservableProperty]
    private string colorHex;

    [ObservableProperty]
    private double x;

    [ObservableProperty]
    private double y;

    [ObservableProperty]
    private double width;

    [ObservableProperty]
    private double height;

    public Brush BackgroundBrush =>
        new SolidColorBrush(
            (Color)ColorConverter.ConvertFromString(ColorHex)!
        );

    public NoteViewModel(Note note)
    {
        Id = note.Id;
        text = note.Text;
        colorHex = note.ColorHex;
        x = note.X;
        y = note.Y;
        width = note.Width;
        height = note.Height;
    }

    partial void OnColorHexChanged(string value)
    {
        OnPropertyChanged(nameof(BackgroundBrush));
    }
}