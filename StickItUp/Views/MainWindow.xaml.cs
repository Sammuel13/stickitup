using System.Windows;
using StickItUp.ViewModels;

namespace StickItUp.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }

    private void CreateNote_Click(object sender, RoutedEventArgs e)
    {
        NoteWindow note = new NoteWindow();

        note.Left = 300;
        note.Top = 200;

        note.Show();
    }
}