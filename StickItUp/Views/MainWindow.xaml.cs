using System.Collections.Specialized;
using System.Windows;
using StickItUp.ViewModels;

namespace StickItUp.Views;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;

    public MainWindow()
    {
        InitializeComponent();

        _viewModel = new MainViewModel();
        DataContext = _viewModel;

        _viewModel.NoteManager.Notes.CollectionChanged +=
            Notes_CollectionChanged;
    }

    private void Notes_CollectionChanged(
        object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.NewItems != null)
        {
            foreach (NoteViewModel note in e.NewItems)
            {
                var window = new NoteWindow(note);

                window.Closed += (_, _) =>
                {
                    _viewModel.NoteManager.RemoveNote(note);
                };

                window.Show();
            }
        }
    }
}