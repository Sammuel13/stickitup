using CommunityToolkit.Mvvm.ComponentModel;

namespace StickItUp.ViewModels;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private string windowTitle = "StickItUp";
}