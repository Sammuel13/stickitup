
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

public partial class NoteControl : UserControl
{
    private NoteViewModel? _viewModel;

    private NoteImageViewModel? _draggingImage;
    private FrameworkElement? _draggingImageElement;

    private Point _imageDragStartPoint;
    private double _imageStartX;
    private double _imageStartY;

    public event MouseButtonEventHandler? HeaderDragRequested;
    public event RoutedEventHandler? CloseRequested;

    public NoteControl()
    {
        InitializeComponent();
    }
    
    public NoteControl(NoteViewModel viewModel)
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

        NoteInkCanvas.Strokes.StrokesChanged += InkCanvas_StrokesChanged;
        _viewModel.PropertyChanged += ViewModel_PropertyChanged;

        UpdateInkCanvasMode();
    }

    // Drawing mode
    private void UpdateInkCanvasMode()
    {
        if (!_viewModel.IsDrawingMode || _viewModel.IsImageMode)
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
            e.PropertyName == nameof(NoteViewModel.IsEraserMode) ||
            e.PropertyName == nameof(NoteViewModel.IsImageMode))
        {
            UpdateInkCanvasMode();

            if (!_viewModel.IsImageMode)
            {
                CancelImageDrag();
            }
        }
    }

    // Drawing persistence
    private void InkCanvas_StrokesChanged(
        object? sender,
        StrokeCollectionChangedEventArgs e)
    {
        SaveDrawing();
    }

    public void SaveDrawing()
    {
        using var stream = new MemoryStream();

        NoteInkCanvas.Strokes.Save(stream);

        _viewModel.DrawingData =
            Convert.ToBase64String(stream.ToArray());
    }

    // Select and start moving an image
    private void Image_PreviewMouseLeftButtonDown(
        object sender,
        MouseButtonEventArgs e)
    {
        if (!_viewModel.IsImageMode)
            return;

        if (sender is not FrameworkElement element ||
            element.DataContext is not NoteImageViewModel image)
            return;

        DependencyObject? source =
            e.OriginalSource as DependencyObject;

        if (FindParentButton(source) != null ||
            FindParentThumb(source) != null)
        {
            return;
        }

        _viewModel.SelectImage(image);

        _draggingImage = image;
        _draggingImageElement = element;

        _imageDragStartPoint = e.GetPosition(NoteInkCanvas);
        _imageStartX = image.X;
        _imageStartY = image.Y;

        element.CaptureMouse();

        e.Handled = true;
    }

    private void Image_PreviewMouseMove(
        object sender,
        MouseEventArgs e)
    {
        if (!_viewModel.IsImageMode ||
            _draggingImage == null ||
            e.LeftButton != MouseButtonState.Pressed)
        {
            return;
        }

        Point currentPoint = e.GetPosition(NoteInkCanvas);

        double deltaX = currentPoint.X - _imageDragStartPoint.X;
        double deltaY = currentPoint.Y - _imageDragStartPoint.Y;

        _draggingImage.X = _imageStartX + deltaX;
        _draggingImage.Y = _imageStartY + deltaY;

        e.Handled = true;
    }

    private void Image_PreviewMouseLeftButtonUp(
        object sender,
        MouseButtonEventArgs e)
    {
        DependencyObject? source =
            e.OriginalSource as DependencyObject;

        if (FindParentButton(source) != null ||
            FindParentThumb(source) != null)
        {
            return;
        }

        if (_draggingImage == null)
            return;

        FinishImageDrag();

        e.Handled = true;
    }

    private void FinishImageDrag()
    {
        if (_draggingImageElement != null &&
            _draggingImageElement.IsMouseCaptured)
        {
            _draggingImageElement.ReleaseMouseCapture();
        }

        _draggingImage = null;
        _draggingImageElement = null;
    }

    private void CancelImageDrag()
    {
        FinishImageDrag();
    }

    // Resize image
    private void ImageResizeThumb_DragDelta(
        object sender,
        DragDeltaEventArgs e)
    {
        if (!_viewModel.IsImageMode)
            return;

        if (sender is not Thumb thumb ||
            thumb.DataContext is not NoteImageViewModel image)
            return;

        _viewModel.SelectImage(image);

        image.Width = Math.Max(40, image.Width + e.HorizontalChange);
        image.Height = Math.Max(40, image.Height + e.VerticalChange);
    }

    // Delete image
    private void DeleteImageButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (!_viewModel.IsImageMode)
            return;

        if (sender is not Button button ||
            button.DataContext is not NoteImageViewModel image)
            return;

        CancelImageDrag();

        _viewModel.Images.Remove(image);
        _viewModel.DeselectImages();

        e.Handled = true;
    }

    // Helpers
    private static Button? FindParentButton(DependencyObject? element)
    {
        while (element != null)
        {
            if (element is Button button)
                return button;

            element = VisualTreeHelper.GetParent(element);
        }

        return null;
    }

    private static Thumb? FindParentThumb(DependencyObject? element)
    {
        while (element != null)
        {
            if (element is Thumb thumb)
                return thumb;

            element = VisualTreeHelper.GetParent(element);
        }

        return null;
    }

    // Header events are handled by the host window.
    private void Header_MouseLeftButtonDown(
        object sender,
        MouseButtonEventArgs e)
    {
        if (e.OriginalSource is DependencyObject source &&
            FindParentButton(source) != null)
        {
            return;
        }

        HeaderDragRequested?.Invoke(this, e);
    }

    private void CloseButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        CloseRequested?.Invoke(this, e);
    }
}
