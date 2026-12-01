
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using StickItUp.ViewModels;

namespace StickItUp.Views;

public partial class NoteWindow : Window
{
    private bool _initializing = true;

    private readonly NoteViewModel _viewModel;

    public NoteWindow(NoteViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        DataContext = viewModel;

        // Restore saved position and size.
        Width = viewModel.Width;
        Height = viewModel.Height;
        Left = viewModel.X;
        Top = viewModel.Y;

        SizeChanged += NoteWindow_SizeChanged;
        LocationChanged += NoteWindow_LocationChanged;

        _initializing = false;
    }

    private void Header_MouseLeftButtonDown(
        object sender, MouseButtonEventArgs e)
    {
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
                // Ignore interrupted drag operations.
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

    private void ResizeThumb_DragDelta(
        object sender, DragDeltaEventArgs e)
    {
        if (sender is not Thumb thumb)
            return;

        string direction = thumb.Tag?.ToString() ?? "";

        double oldWidth = Width;
        double oldHeight = Height;

        bool resizeLeft = direction.Contains("Left");
        bool resizeRight = direction.Contains("Right");
        bool resizeTop = direction.Contains("Top");
        bool resizeBottom = direction.Contains("Bottom");

        if (resizeLeft)
        {
            Width = Math.Max(MinWidth, Width - e.HorizontalChange);
            Left += oldWidth - Width;
        }
        else if (resizeRight)
        {
            Width = Math.Max(MinWidth, Width + e.HorizontalChange);
        }

        if (resizeTop)
        {
            Height = Math.Max(MinHeight, Height - e.VerticalChange);
            Top += oldHeight - Height;
        }
        else if (resizeBottom)
        {
            Height = Math.Max(MinHeight, Height + e.VerticalChange);
        }
    }

    private void NoteWindow_SizeChanged(
        object? sender, SizeChangedEventArgs e)
    {
        if (_initializing)
            return;

        _viewModel.Width = Width;
        _viewModel.Height = Height;
    }

    private void NoteWindow_LocationChanged(
        object? sender, EventArgs e)
    {
        if (_initializing)
            return;

        _viewModel.X = Left;
        _viewModel.Y = Top;
    }
}
