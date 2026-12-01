using CommunityToolkit.Mvvm.ComponentModel;

namespace StickItUp.Models;

public partial class NoteColor : ObservableObject
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [ObservableProperty]
    private string name = "New Color";

    [ObservableProperty]
    private string hex = "#F0DDFB";
}