using System.ComponentModel;
using System.Windows.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using StickItUp.Models;

namespace StickItUp.ViewModels;

public partial class NoteViewModel : ObservableObject
{
    public Guid Id { get; }

    [ObservableProperty]
    private string text = "";

    [ObservableProperty]
    private NoteColor? color;

    [ObservableProperty]
    private double x;

    [ObservableProperty]
    private double y;

    [ObservableProperty]
    private double width;

    [ObservableProperty]
    private double height;

    [ObservableProperty]
    private string drawingData = "";

    [ObservableProperty]
    private bool isDrawingMode;

    [ObservableProperty]
    private bool isEraserMode;

    public string ColorHex => Color?.Hex ?? "#F0DDFB";

    public Brush BackgroundBrush =>
        new SolidColorBrush(
            (Color)ColorConverter.ConvertFromString(ColorHex)!
        );

    public NoteViewModel(Note note)
    {
        Id = note.Id;
        Text = note.Text;
        Color = note.Color;
        X = note.X;
        Y = note.Y;
        Width = note.Width;
        Height = note.Height;
        DrawingData = note.DrawingData;
    }

    partial void OnColorChanged(NoteColor? oldValue, NoteColor? newValue)
    {
        if (oldValue != null)
            oldValue.PropertyChanged -= Color_PropertyChanged;

        if (newValue != null)
            newValue.PropertyChanged += Color_PropertyChanged;

        RefreshColor();
    }

    private void Color_PropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(NoteColor.Hex))
            RefreshColor();
    }

    private void RefreshColor()
    {
        OnPropertyChanged(nameof(ColorHex));
        OnPropertyChanged(nameof(BackgroundBrush));
    }
}