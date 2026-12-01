using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StickItUp.Models;
using StickItUp.ViewModels;

namespace StickItUp.Services;

public partial class NoteManager : ObservableObject
{
    public ObservableCollection<NoteViewModel> Notes { get; } = new();

    [ObservableProperty]
    private NoteViewModel? selectedNote;

    public NoteColor? DefaultColor { get; set; }

    [RelayCommand]
    private void CreateNote()
    {
        var note = new Note
        {
            Text = "",
            Color = DefaultColor,
            X = 300 + (Notes.Count * 25),
            Y = 200 + (Notes.Count * 25),
            Width = 250,
            Height = 220
        };

        var viewModel = new NoteViewModel(note);

        Notes.Add(viewModel);
        SelectedNote = viewModel;
    }

    public void RemoveNote(NoteViewModel note)
    {
        Notes.Remove(note);

        if (SelectedNote == note)
            SelectedNote = Notes.LastOrDefault();
    }
}