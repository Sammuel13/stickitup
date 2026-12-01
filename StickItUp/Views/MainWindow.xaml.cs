using System.Collections.Specialized;
using System.Windows;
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

        // Open notes that were loaded from the saved data.
        foreach (var note in _viewModel.NoteManager.Notes)
        {
            OpenNoteWindow(note);
        }

        // Save one last time when closing the Manager.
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
}