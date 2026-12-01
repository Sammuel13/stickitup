
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;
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

    [ObservableProperty]
    private bool isImageMode;

    public ObservableCollection<NoteImageViewModel> Images { get; } = new();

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

        foreach (var image in note.Images)
        {
            Images.Add(new NoteImageViewModel(image));
        }
    }

    public void SelectImage(NoteImageViewModel selectedImage)
    {
        foreach (var image in Images)
        {
            image.IsSelected = image == selectedImage;
        }
    }

    public void DeselectImages()
    {
        foreach (var image in Images)
        {
            image.IsSelected = false;
        }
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

public partial class NoteImageViewModel : ObservableObject
{
    public Guid Id { get; }

    [ObservableProperty]
    private string imageData = "";

    [ObservableProperty]
    private double x;

    [ObservableProperty]
    private double y;

    [ObservableProperty]
    private double width = 100;

    [ObservableProperty]
    private double height = 100;

    [ObservableProperty]
    private bool isSelected;

    public ImageSource? ImageSource
    {
        get
        {
            if (string.IsNullOrWhiteSpace(ImageData))
                return null;

            try
            {
                byte[] bytes = Convert.FromBase64String(ImageData);

                using var stream = new MemoryStream(bytes);

                var bitmap = new BitmapImage();

                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.StreamSource = stream;
                bitmap.EndInit();
                bitmap.Freeze();

                return bitmap;
            }
            catch (FormatException)
            {
                return null;
            }
            catch (IOException)
            {
                return null;
            }
            catch (NotSupportedException)
            {
                return null;
            }
            catch (ArgumentException)
            {
                return null;
            }
        }
    }

    partial void OnImageDataChanged(string value)
    {
        OnPropertyChanged(nameof(ImageSource));
    }

    public NoteImageViewModel(NoteImage image)
    {
        Id = image.Id;
        ImageData = image.ImageData;
        X = image.X;
        Y = image.Y;
        Width = image.Width;
        Height = image.Height;
    }

    public NoteImage ToModel()
    {
        return new NoteImage
        {
            Id = Id,
            ImageData = ImageData,
            X = X,
            Y = Y,
            Width = Width,
            Height = Height
        };
    }
}
