using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StickItUp.Models;
using StickItUp.ViewModels;

namespace StickItUp.Services;

public partial class NoteManager : ObservableObject
{
    public ObservableCollection<NoteViewModel> Notes { get; } = new();

    [RelayCommand]
    private void CreateNote()
    {
        var note = new Note
        {
            Text = "",
            ColorHex = "#F0DDFB",
            X = 300 + (Notes.Count * 25),
            Y = 200 + (Notes.Count * 25),
            Width = 250,
            Height = 220
        };

        Notes.Add(new NoteViewModel(note));
    }

    public void RemoveNote(NoteViewModel note)
    {
        Notes.Remove(note);
    }
}