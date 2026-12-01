using System.Windows;
using StickItUp;

namespace StickItUp;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void CreateNote_Click(object sender, RoutedEventArgs e)
    {
        NoteWindow note = new NoteWindow();

        note.Left = 300;
        note.Top = 200;

        note.Show();
    }
}