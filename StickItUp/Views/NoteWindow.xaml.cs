using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using StickItUp.ViewModels;

namespace StickItUp.Views;

public partial class NoteWindow : Window
{
    public NoteWindow(NoteViewModel viewModel)
    {
        InitializeComponent();

        DataContext = viewModel;
    }

    
    private void Header_MouseLeftButtonDown(
        object sender, MouseButtonEventArgs e)
    {
        // Do not drag when clicking the close button
        if (e.OriginalSource is DependencyObject source &&
            FindParentButton(source) != null)
        {
            return;
        }

        if (e.LeftButton == MouseButtonState.Pressed)
        {
            try
            {
                DragMove();
            }
            catch (InvalidOperationException)
            {
                // Ignore interrupted drag operations
            }
        }
    }

    private static Button? FindParentButton(DependencyObject element)
    {
        while (element != null)
        {
            if (element is Button button)
                return button;

            element = VisualTreeHelper.GetParent(element);
        }

        return null;
    }


    private void CloseButton_Click(
        object sender, RoutedEventArgs e)
    {
        Close();
    }
}