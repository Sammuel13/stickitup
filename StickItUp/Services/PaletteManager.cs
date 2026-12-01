
using System.Collections.ObjectModel;
using System.Windows.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StickItUp.Models;

namespace StickItUp.Services;

public partial class PaletteManager : ObservableObject
{
    public ObservableCollection<ColorPalette> Palettes { get; } = new();

    [ObservableProperty]
    private ColorPalette? selectedPalette;

    [ObservableProperty]
    private NoteColor? selectedColor;

    [ObservableProperty]
    private Color selectedColorValue =
        (Color)ColorConverter.ConvertFromString("#F0DDFB")!;

    public PaletteManager()
    {
        var defaultPalette = new ColorPalette
        {
            Name = "My Palette"
        };

        Palettes.Add(defaultPalette);
        SelectedPalette = defaultPalette;
    }

    partial void OnSelectedColorChanged(NoteColor? value)
    {
        if (value == null)
            return;

        SelectedColorValue =
            (Color)ColorConverter.ConvertFromString(value.Hex)!;
    }

    partial void OnSelectedColorValueChanged(Color value)
    {
        if (SelectedColor != null)
            SelectedColor.Hex = value.ToString();
    }

    partial void OnSelectedPaletteChanged(ColorPalette? value)
    {
        SelectedColor = value?.Colors.FirstOrDefault();
    }

    [RelayCommand]
    private void CreatePalette()
    {
        var palette = new ColorPalette
        {
            Name = $"New Palette {Palettes.Count + 1}"
        };

        Palettes.Add(palette);
        SelectedPalette = palette;
    }

    [RelayCommand]
    private void DeletePalette()
    {
        if (SelectedPalette == null)
            return;

        Palettes.Remove(SelectedPalette);

        SelectedPalette = Palettes.FirstOrDefault();
    }

    [RelayCommand]
    private void AddColor()
    {
        if (SelectedPalette == null)
            return;

        var color = new NoteColor
        {
            Name = $"Color {SelectedPalette.Colors.Count + 1}",
            Hex = SelectedColorValue.ToString()
        };

        SelectedPalette.Colors.Add(color);
        SelectedColor = color;
    }

    [RelayCommand]
    private void RemoveColor()
    {
        if (SelectedPalette == null || SelectedColor == null)
            return;

        SelectedPalette.Colors.Remove(SelectedColor);
        SelectedColor = SelectedPalette.Colors.FirstOrDefault();
    }
}
