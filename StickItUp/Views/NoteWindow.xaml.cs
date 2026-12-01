
using System;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Ink;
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

        // Restore saved drawing.
        if (!string.IsNullOrWhiteSpace(viewModel.DrawingData))
        {
            try
            {
                byte[] drawingBytes =
                    Convert.FromBase64String(viewModel.DrawingData);

                using var stream = new MemoryStream(drawingBytes);

                NoteInkCanvas.Strokes = new StrokeCollection(stream);
            }
            catch (FormatException)
            {
                NoteInkCanvas.Strokes.Clear();
            }
            catch (ArgumentException)
            {
                NoteInkCanvas.Strokes.Clear();
            }
        }

        // Detect both added and removed strokes.
        NoteInkCanvas.Strokes.StrokesChanged += InkCanvas_StrokesChanged;

        _viewModel.PropertyChanged += ViewModel_PropertyChanged;

        UpdateInkCanvasMode();

        Width = viewModel.Width;
        Height = viewModel.Height;
        Left = viewModel.X;
        Top = viewModel.Y;

        SizeChanged += NoteWindow_SizeChanged;
        LocationChanged += NoteWindow_LocationChanged;
        Closing += NoteWindow_Closing;

        _initializing = false;
    }

    private void UpdateInkCanvasMode()
    {
        if (!_viewModel.IsDrawingMode)
        {
            NoteInkCanvas.EditingMode = InkCanvasEditingMode.None;
        }
        else if (_viewModel.IsEraserMode)
        {
            NoteInkCanvas.EditingMode =
                InkCanvasEditingMode.EraseByStroke;
        }
        else
        {
            NoteInkCanvas.EditingMode = InkCanvasEditingMode.Ink;
        }
    }

    private void ViewModel_PropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(NoteViewModel.IsDrawingMode) ||
            e.PropertyName == nameof(NoteViewModel.IsEraserMode))
        {
            UpdateInkCanvasMode();
        }
    }

    // Detect additions and removals.
    private void InkCanvas_StrokesChanged(
        object? sender,
        StrokeCollectionChangedEventArgs e)
    {
        SaveDrawing();
    }

    private void SaveDrawing()
    {
        using var stream = new MemoryStream();

        NoteInkCanvas.Strokes.Save(stream);

        _viewModel.DrawingData =
            Convert.ToBase64String(stream.ToArray());
    }

    private void NoteWindow_Closing(
        object? sender,
        System.ComponentModel.CancelEventArgs e)
    {
        SaveDrawing();
    }

    private void Header_MouseLeftButtonDown(
        object sender,
        MouseButtonEventArgs e)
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
