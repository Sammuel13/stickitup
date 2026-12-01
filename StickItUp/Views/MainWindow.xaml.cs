
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Windows;
using Microsoft.Win32;
using StickItUp.Models;
using StickItUp.ViewModels;

namespace StickItUp.Views;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;

    private readonly Dictionary<NoteViewModel, NoteWindow> _noteWindows = new();

    private CanvasWindow? _canvasWindow;

    private bool _isClosing;

    public MainWindow()
    {
        InitializeComponent();

        _viewModel = new MainViewModel();
        DataContext = _viewModel;

        _viewModel.NoteManager.Notes.CollectionChanged +=
            Notes_CollectionChanged;

        foreach (var note in _viewModel.NoteManager.Notes)
        {
            OpenNoteWindow(note);
        }

        Closing += (_, _) =>
        {
            _isClosing = true;

            _canvasWindow?.Close();

            _viewModel.SaveData();
        };
    }

    private void Notes_CollectionChanged(
        object? sender,
        NotifyCollectionChangedEventArgs e)
    {
        if (e.NewItems == null)
            return;

        foreach (NoteViewModel note in e.NewItems)
        {
            OpenNoteWindow(note);
        }
    }

    private void OpenNoteWindow(NoteViewModel note)
    {
        var window = new NoteWindow(note);

        _noteWindows[note] = window;

        window.Closed += (_, _) =>
        {
            _noteWindows.Remove(note);

            if (!_isClosing &&
                _viewModel.NoteManager.Notes.Contains(note))
            {
                _viewModel.NoteManager.RemoveNote(note);
            }
        };

        // If the canvas is open, add the new note directly to it.
        if (_canvasWindow != null)
        {
            NoteControl control = window.DetachNoteControl();

            window.Hide();

            _canvasWindow.AddNote(note, control);
        }
        else
        {
            window.Show();
        }
    }

    // Open fullscreen canvas.
    private void FullscreenButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (_canvasWindow != null)
            return;

        var canvasNotes =
            new List<(NoteViewModel ViewModel, NoteControl Control)>();

        foreach (var note in _viewModel.NoteManager.Notes.ToList())
        {
            if (!_noteWindows.TryGetValue(note, out var window))
                continue;

            NoteControl control = window.DetachNoteControl();

            window.Hide();

            canvasNotes.Add((note, control));
        }

        if (canvasNotes.Count == 0)
            return;

        _canvasWindow = new CanvasWindow(_viewModel, canvasNotes);

        _canvasWindow.NoteCloseRequested +=
            CanvasWindow_NoteCloseRequested;

        _canvasWindow.ExitRequested +=
            CanvasWindow_ExitRequested;

        _canvasWindow.Show();
    }

    // A note was closed inside the canvas.
    private void CanvasWindow_NoteCloseRequested(
        object? sender,
        NoteViewModel note)
    {
        if (_viewModel.NoteManager.Notes.Contains(note))
        {
            _viewModel.NoteManager.RemoveNote(note);
        }

        if (_noteWindows.TryGetValue(note, out var window))
        {
            window.Close();
        }
    }

    // Restore individual windows after leaving the canvas.
    
    private void CanvasWindow_ExitRequested(
        object? sender,
        EventArgs e)
    {
        if (sender is not CanvasWindow canvas)
            return;

        canvas.NoteCloseRequested -=
            CanvasWindow_NoteCloseRequested;

        canvas.ExitRequested -=
            CanvasWindow_ExitRequested;

        if (_canvasWindow == canvas)
            _canvasWindow = null;

        if (_isClosing)
            return;

        foreach (var note in _viewModel.NoteManager.Notes.ToList())
        {
            if (!_noteWindows.TryGetValue(note, out var window))
                continue;

            // Synchronize the original window with the canvas state.
            window.Left = note.X;
            window.Top = note.Y;
            window.Width = note.Width;
            window.Height = note.Height;

            window.RestoreNoteControl();
            window.Show();
        }

        _viewModel.SaveData();
    }


    private void AddImageButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        var selectedNote = _viewModel.NoteManager.SelectedNote;

        if (selectedNote == null)
        {
            MessageBox.Show(
                "Selecione uma nota primeiro.",
                "StickItUp",
                MessageBoxButton.OK,
                MessageBoxImage.Information
            );

            return;
        }

        var dialog = new OpenFileDialog
        {
            Title = "Selecionar imagem",
            Filter = "Imagens|*.png;*.jpg;*.jpeg;*.bmp;*.gif;*.tif;*.tiff|Todos os arquivos|*.*",
            Multiselect = false
        };

        if (dialog.ShowDialog() != true)
            return;

        try
        {
            byte[] imageBytes = File.ReadAllBytes(dialog.FileName);

            var image = new NoteImage
            {
                ImageData = Convert.ToBase64String(imageBytes),
                X = 10 + (selectedNote.Images.Count * 10),
                Y = 10 + (selectedNote.Images.Count * 10),
                Width = 120,
                Height = 120
            };

            selectedNote.Images.Add(new NoteImageViewModel(image));

            _viewModel.SaveData();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Não foi possível adicionar a imagem.\n\n{ex.Message}",
                "Erro",
                MessageBoxButton.OK,
                MessageBoxImage.Error
            );
        }
    }
}
