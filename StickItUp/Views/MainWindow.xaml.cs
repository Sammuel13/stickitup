
using System.Collections.Specialized;
using System.IO;
using System.Windows;
using Microsoft.Win32;
using StickItUp.Models;
using StickItUp.ViewModels;

namespace StickItUp.Views;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;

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
            _viewModel.SaveData();
        };
    }

    private void Notes_CollectionChanged(
        object? sender, NotifyCollectionChangedEventArgs e)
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

        window.Closed += (_, _) =>
        {
            if (!_isClosing)
            {
                _viewModel.NoteManager.RemoveNote(note);
            }
        };

        window.Show();
    }

    private void AddImageButton_Click(object sender, RoutedEventArgs e)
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
