
using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StickItUp.Data;
using StickItUp.Models;
using StickItUp.Services;

namespace StickItUp.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly DataService _dataService = new();
    private bool _isLoading;

    private readonly DispatcherTimer _saveTimer = new()
    {
        Interval = TimeSpan.FromMilliseconds(500)
    };

    private readonly List<ColorPalette> _observedPalettes = new();
    private readonly List<NoteColor> _observedColors = new();
    private readonly List<NoteViewModel> _observedNotes = new();
    private readonly List<NoteImageViewModel> _observedImages = new();

    public string WindowTitle => "StickItUp";

    public NoteManager NoteManager { get; } = new();
    public PaletteManager PaletteManager { get; } = new();

    public MainViewModel()
    {
        _saveTimer.Tick += (_, _) =>
        {
            _saveTimer.Stop();
            SaveData();
        };

        PaletteManager.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(PaletteManager.SelectedColor))
            {
                NoteManager.DefaultColor = PaletteManager.SelectedColor;
            }

            if (e.PropertyName == nameof(PaletteManager.SelectedColor) ||
                e.PropertyName == nameof(PaletteManager.SelectedPalette))
            {
                ScheduleSaveData();
            }
        };

        LoadData();

        PaletteManager.Palettes.CollectionChanged += Palettes_CollectionChanged;
        NoteManager.Notes.CollectionChanged += Notes_CollectionChanged;

        RefreshSubscriptions();
    }

    private void LoadData()
    {
        _isLoading = true;

        try
        {
            var data = _dataService.Load();

            if (data.Palettes.Count > 0)
            {
                PaletteManager.Palettes.Clear();

                foreach (var paletteData in data.Palettes)
                {
                    var palette = new ColorPalette
                    {
                        Id = paletteData.Id,
                        Name = paletteData.Name
                    };

                    foreach (var colorData in paletteData.Colors)
                    {
                        palette.Colors.Add(new NoteColor
                        {
                            Id = colorData.Id,
                            Name = colorData.Name,
                            Hex = colorData.Hex
                        });
                    }

                    PaletteManager.Palettes.Add(palette);
                }
            }

            var colorLookup = PaletteManager.Palettes
                .SelectMany(p => p.Colors)
                .ToDictionary(c => c.Id);

            NoteManager.Notes.Clear();

            foreach (var noteData in data.Notes)
            {
                NoteColor? color = null;

                if (noteData.ColorId.HasValue)
                    colorLookup.TryGetValue(noteData.ColorId.Value, out color);

                var note = new Note
                {
                    Id = noteData.Id,
                    Text = noteData.Text,
                    Color = color,
                    X = noteData.X,
                    Y = noteData.Y,
                    Width = noteData.Width,
                    Height = noteData.Height,
                    DrawingData = noteData.DrawingData,

                    Images = (noteData.Images ?? new()).Select(image => new NoteImage
                    {
                        Id = image.Id,
                        ImageData = image.ImageData,
                        X = image.X,
                        Y = image.Y,
                        Width = image.Width,
                        Height = image.Height
                    }).ToList()
                };

                NoteManager.Notes.Add(new NoteViewModel(note));
            }

            PaletteManager.SelectedPalette =
                PaletteManager.Palettes.FirstOrDefault(
                    p => p.Id == data.SelectedPaletteId)
                ?? PaletteManager.Palettes.FirstOrDefault();

            PaletteManager.SelectedColor =
                PaletteManager.SelectedPalette?.Colors.FirstOrDefault(
                    c => c.Id == data.SelectedColorId)
                ?? PaletteManager.SelectedPalette?.Colors.FirstOrDefault();

            NoteManager.DefaultColor = PaletteManager.SelectedColor;
        }
        finally
        {
            _isLoading = false;
        }
    }

    // Save immediately when explicitly requested.
    public void SaveData()
    {
        if (_isLoading)
            return;

        _saveTimer.Stop();

        var data = new StickItUpData
        {
            SelectedPaletteId = PaletteManager.SelectedPalette?.Id,
            SelectedColorId = PaletteManager.SelectedColor?.Id,

            Palettes = PaletteManager.Palettes.Select(p => new PaletteData
            {
                Id = p.Id,
                Name = p.Name,
                Colors = p.Colors.Select(c => new ColorData
                {
                    Id = c.Id,
                    Name = c.Name,
                    Hex = c.Hex
                }).ToList()
            }).ToList(),

            Notes = NoteManager.Notes.Select(n => new NoteData
            {
                Id = n.Id,
                Text = n.Text,
                ColorId = n.Color?.Id,
                X = n.X,
                Y = n.Y,
                Width = n.Width,
                Height = n.Height,
                DrawingData = n.DrawingData,

                Images = n.Images.Select(image => new NoteImageData
                {
                    Id = image.Id,
                    ImageData = image.ImageData,
                    X = image.X,
                    Y = image.Y,
                    Width = image.Width,
                    Height = image.Height
                }).ToList()

            }).ToList()
        };

        _dataService.Save(data);
    }

    // Delay saving until the user stops making changes.
    private void ScheduleSaveData()
    {
        if (_isLoading)
            return;

        _saveTimer.Stop();
        _saveTimer.Start();
    }

    private void Palettes_CollectionChanged(
        object? sender,
        NotifyCollectionChangedEventArgs e)
    {
        RefreshSubscriptions();
        ScheduleSaveData();
    }

    private void Notes_CollectionChanged(
        object? sender,
        NotifyCollectionChangedEventArgs e)
    {
        RefreshSubscriptions();
        ScheduleSaveData();
    }

    private void Colors_CollectionChanged(
        object? sender,
        NotifyCollectionChangedEventArgs e)
    {
        RefreshSubscriptions();
        ScheduleSaveData();
    }

    private void Images_CollectionChanged(
        object? sender,
        NotifyCollectionChangedEventArgs e)
    {
        RefreshSubscriptions();
        ScheduleSaveData();
    }

    private void ObservedObject_PropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        ScheduleSaveData();
    }

    private void RefreshSubscriptions()
    {
        foreach (var palette in _observedPalettes)
        {
            palette.PropertyChanged -= ObservedObject_PropertyChanged;
            palette.Colors.CollectionChanged -= Colors_CollectionChanged;
        }

        foreach (var color in _observedColors)
            color.PropertyChanged -= ObservedObject_PropertyChanged;

        foreach (var note in _observedNotes)
        {
            note.PropertyChanged -= ObservedObject_PropertyChanged;
            note.Images.CollectionChanged -= Images_CollectionChanged;
        }

        foreach (var image in _observedImages)
            image.PropertyChanged -= ObservedObject_PropertyChanged;

        _observedPalettes.Clear();
        _observedColors.Clear();
        _observedNotes.Clear();
        _observedImages.Clear();

        foreach (var palette in PaletteManager.Palettes)
        {
            palette.PropertyChanged += ObservedObject_PropertyChanged;
            palette.Colors.CollectionChanged += Colors_CollectionChanged;
            _observedPalettes.Add(palette);

            foreach (var color in palette.Colors)
            {
                color.PropertyChanged += ObservedObject_PropertyChanged;
                _observedColors.Add(color);
            }
        }

        foreach (var note in NoteManager.Notes)
        {
            note.PropertyChanged += ObservedObject_PropertyChanged;
            note.Images.CollectionChanged += Images_CollectionChanged;
            _observedNotes.Add(note);

            foreach (var image in note.Images)
            {
                image.PropertyChanged += ObservedObject_PropertyChanged;
                _observedImages.Add(image);
            }
        }
    }

    [RelayCommand]
    private void ApplySelectedColorToNote()
    {
        if (NoteManager.SelectedNote == null ||
            PaletteManager.SelectedColor == null)
            return;

        NoteManager.SelectedNote.Color = PaletteManager.SelectedColor;
        SaveData();
    }

    [RelayCommand]
    private void SelectTextMode()
    {
        if (NoteManager.SelectedNote == null)
            return;

        var note = NoteManager.SelectedNote;

        note.IsDrawingMode = false;
        note.IsEraserMode = false;
        note.IsImageMode = false;
        note.DeselectImages();
    }

    [RelayCommand]
    private void SelectDrawingMode()
    {
        if (NoteManager.SelectedNote == null)
            return;

        var note = NoteManager.SelectedNote;

        note.IsDrawingMode = true;
        note.IsEraserMode = false;
        note.IsImageMode = false;
        note.DeselectImages();
    }

    [RelayCommand]
    private void SelectEraserMode()
    {
        if (NoteManager.SelectedNote == null)
            return;

        var note = NoteManager.SelectedNote;

        note.IsDrawingMode = true;
        note.IsEraserMode = true;
        note.IsImageMode = false;
        note.DeselectImages();
    }

    [RelayCommand]
    private void SelectImageMode()
    {
        if (NoteManager.SelectedNote == null)
            return;

        var note = NoteManager.SelectedNote;

        note.IsDrawingMode = false;
        note.IsEraserMode = false;
        note.IsImageMode = true;
        note.DeselectImages();
    }
}
