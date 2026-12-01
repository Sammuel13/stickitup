
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Win32;
using StickItUp.Models;
using StickItUp.ViewModels;

namespace StickItUp.Views;

public partial class CanvasWindow : Window
{
    private readonly MainViewModel _viewModel;

    private readonly List<(NoteViewModel ViewModel, NoteControl Control)> _notes = new();

    private readonly Dictionary<NoteControl, List<Thumb>> _resizeThumbs = new();

    private NoteControl? _draggingControl;

    private Point _dragStartPoint;
    private double _startX;
    private double _startY;

    public event EventHandler? ExitRequested;
    public event EventHandler<NoteViewModel>? NoteCloseRequested;

    public CanvasWindow(
        MainViewModel viewModel,
        IEnumerable<(NoteViewModel ViewModel, NoteControl Control)> notes)
    {
        InitializeComponent();

        _viewModel = viewModel;
        DataContext = _viewModel;

        foreach (var note in notes)
        {
            AddNote(note.ViewModel, note.Control);
        }
    }

    public void AddNote(
        NoteViewModel viewModel,
        NoteControl control)
    {
        control.Width = viewModel.Width;
        control.Height = viewModel.Height;
        control.MinWidth = 180;
        control.MinHeight = 150;

        Canvas.SetLeft(control, viewModel.X);
        Canvas.SetTop(control, viewModel.Y);

        control.HeaderDragRequested += NoteControl_HeaderDragRequested;
        control.CloseRequested += NoteControl_CloseRequested;
        control.PreviewMouseLeftButtonDown += NoteControl_PreviewMouseLeftButtonDown;

        _notes.Add((viewModel, control));
        NotesCanvas.Children.Add(control);

        CreateResizeThumbs(control);
        UpdateResizeThumbs(control);
    }

    private void CreateResizeThumbs(NoteControl control)
    {
        var thumbs = new List<Thumb>();

        AddThumb("Top", 0, 6, Cursors.SizeNS);
        AddThumb("Bottom", 0, 6, Cursors.SizeNS);
        AddThumb("Left", 6, 0, Cursors.SizeWE);
        AddThumb("Right", 6, 0, Cursors.SizeWE);

        AddThumb("TopLeft", 12, 12, Cursors.SizeNWSE);
        AddThumb("TopRight", 12, 12, Cursors.SizeNESW);
        AddThumb("BottomLeft", 12, 12, Cursors.SizeNESW);
        AddThumb("BottomRight", 12, 12, Cursors.SizeNWSE);

        _resizeThumbs[control] = thumbs;

        void AddThumb(string direction, double width, double height, Cursor cursor)
        {
            var thumb = new Thumb
            {
                Width = width,
                Height = height,
                Background = Brushes.Transparent,
                Cursor = cursor,
                Tag = direction,
                OverridesDefaultStyle = true,
                Template = CreateThumbTemplate()
            };

            thumb.DragDelta += ResizeThumb_DragDelta;

            thumbs.Add(thumb);
            NotesCanvas.Children.Add(thumb);
        }
    }

    private static ControlTemplate CreateThumbTemplate()
    {
        var border = new FrameworkElementFactory(typeof(Border));
        border.SetValue(Border.BackgroundProperty, Brushes.Transparent);

        var template = new ControlTemplate(typeof(Thumb))
        {
            VisualTree = border
        };

        return template;
    }

    private void UpdateResizeThumbs(NoteControl control)
    {
        if (!_resizeThumbs.TryGetValue(control, out var thumbs))
            return;

        double left = Canvas.GetLeft(control);
        double top = Canvas.GetTop(control);
        double width = control.ActualWidth > 0 ? control.ActualWidth : control.Width;
        double height = control.ActualHeight > 0 ? control.ActualHeight : control.Height;

        foreach (var thumb in thumbs)
        {
            string direction = thumb.Tag?.ToString() ?? "";

            double x = left;
            double y = top;

            switch (direction)
            {
                case "Top":
                    x += width / 2;
                    break;

                case "Bottom":
                    x += width / 2;
                    y += height - thumb.Height;
                    break;

                case "Left":
                    y += height / 2;
                    break;

                case "Right":
                    x += width - thumb.Width;
                    y += height / 2;
                    break;

                case "TopLeft":
                    break;

                case "TopRight":
                    x += width - thumb.Width;
                    break;

                case "BottomLeft":
                    y += height - thumb.Height;
                    break;

                case "BottomRight":
                    x += width - thumb.Width;
                    y += height - thumb.Height;
                    break;
            }

            Canvas.SetLeft(thumb, x);
            Canvas.SetTop(thumb, y);
        }
    }

    private void NoteControl_PreviewMouseLeftButtonDown(
        object sender,
        MouseButtonEventArgs e)
    {
        if (sender is not NoteControl control)
            return;

        var note = _notes.FirstOrDefault(
            item => item.Control == control);

        if (note.ViewModel == null)
            return;

        _viewModel.NoteManager.SelectedNote = note.ViewModel;

        Panel.SetZIndex(control, NotesCanvas.Children.Count + 1);

        if (_resizeThumbs.TryGetValue(control, out var thumbs))
        {
            foreach (var thumb in thumbs)
                Panel.SetZIndex(thumb, NotesCanvas.Children.Count + 2);
        }
    }

    private void ToggleMenuButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        SideMenu.Visibility =
            SideMenu.Visibility == Visibility.Visible
                ? Visibility.Collapsed
                : Visibility.Visible;
    }

    private void NoteControl_HeaderDragRequested(
        object? sender,
        MouseButtonEventArgs e)
    {
        if (sender is not NoteControl control ||
            e.LeftButton != MouseButtonState.Pressed)
        {
            return;
        }

        _draggingControl = control;
        _dragStartPoint = e.GetPosition(NotesCanvas);

        _startX = Canvas.GetLeft(control);
        _startY = Canvas.GetTop(control);

        control.CaptureMouse();

        e.Handled = true;
    }

    private void NotesCanvas_PreviewMouseMove(
        object sender,
        MouseEventArgs e)
    {
        if (_draggingControl == null ||
            e.LeftButton != MouseButtonState.Pressed)
        {
            return;
        }

        Point currentPoint = e.GetPosition(NotesCanvas);

        double deltaX = currentPoint.X - _dragStartPoint.X;
        double deltaY = currentPoint.Y - _dragStartPoint.Y;

        double newX = _startX + deltaX;
        double newY = _startY + deltaY;

        Canvas.SetLeft(_draggingControl, newX);
        Canvas.SetTop(_draggingControl, newY);

        var note = _notes.FirstOrDefault(
            item => item.Control == _draggingControl);

        if (note.ViewModel != null)
        {
            note.ViewModel.X = newX;
            note.ViewModel.Y = newY;
        }

        UpdateResizeThumbs(_draggingControl);
    }

    private void NotesCanvas_PreviewMouseLeftButtonUp(
        object sender,
        MouseButtonEventArgs e)
    {
        FinishNoteDrag();
    }

    private void FinishNoteDrag()
    {
        if (_draggingControl == null)
            return;

        if (_draggingControl.IsMouseCaptured)
            _draggingControl.ReleaseMouseCapture();

        _draggingControl = null;
    }

    private void ResizeThumb_DragDelta(
        object sender,
        DragDeltaEventArgs e)
    {
        if (sender is not Thumb thumb)
            return;

        var control = _resizeThumbs
            .FirstOrDefault(item => item.Value.Contains(thumb))
            .Key;

        if (control == null)
            return;

        var note = _notes.FirstOrDefault(
            item => item.Control == control);

        if (note.ViewModel == null)
            return;

        string direction = thumb.Tag?.ToString() ?? "";

        double oldWidth = control.Width;
        double oldHeight = control.Height;

        double left = Canvas.GetLeft(control);
        double top = Canvas.GetTop(control);

        bool resizeLeft = direction.Contains("Left");
        bool resizeRight = direction.Contains("Right");
        bool resizeTop = direction.Contains("Top");
        bool resizeBottom = direction.Contains("Bottom");

        if (resizeLeft)
        {
            control.Width = Math.Max(
                control.MinWidth,
                control.Width - e.HorizontalChange);

            left += oldWidth - control.Width;
        }
        else if (resizeRight)
        {
            control.Width = Math.Max(
                control.MinWidth,
                control.Width + e.HorizontalChange);
        }

        if (resizeTop)
        {
            control.Height = Math.Max(
                control.MinHeight,
                control.Height - e.VerticalChange);

            top += oldHeight - control.Height;
        }
        else if (resizeBottom)
        {
            control.Height = Math.Max(
                control.MinHeight,
                control.Height + e.VerticalChange);
        }

        Canvas.SetLeft(control, left);
        Canvas.SetTop(control, top);

        note.ViewModel.Width = control.Width;
        note.ViewModel.Height = control.Height;
        note.ViewModel.X = left;
        note.ViewModel.Y = top;

        UpdateResizeThumbs(control);
    }

    private void NoteControl_CloseRequested(
        object? sender,
        RoutedEventArgs e)
    {
        if (sender is not NoteControl control)
            return;

        var note = _notes.FirstOrDefault(
            item => item.Control == control);

        if (note.ViewModel == null)
            return;

        control.SaveDrawing();

        control.HeaderDragRequested -= NoteControl_HeaderDragRequested;
        control.CloseRequested -= NoteControl_CloseRequested;
        control.PreviewMouseLeftButtonDown -= NoteControl_PreviewMouseLeftButtonDown;

        if (_resizeThumbs.TryGetValue(control, out var thumbs))
        {
            foreach (var thumb in thumbs)
            {
                thumb.DragDelta -= ResizeThumb_DragDelta;
                NotesCanvas.Children.Remove(thumb);
            }

            _resizeThumbs.Remove(control);
        }

        NotesCanvas.Children.Remove(control);
        _notes.Remove(note);

        NoteCloseRequested?.Invoke(this, note.ViewModel);
    }

    private void AddImageButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        var selectedNote = _viewModel.NoteManager.SelectedNote;

        if (selectedNote == null)
        {
            MessageBox.Show(
                "付箋を選択してください。",
                "StickItUp",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            return;
        }

        var dialog = new OpenFileDialog
        {
            Title = "画像を選択",
            Filter = "画像ファイル|*.png;*.jpg;*.jpeg;*.bmp;*.gif;*.tif;*.tiff|すべてのファイル|*.*",
            Multiselect = false
        };

        if (dialog.ShowDialog() != true)
            return;

        try
        {
            byte[] imageBytes = File.ReadAllBytes(dialog.FileName);

            var image = new NoteImage
            {
                ImageData = Convert.ToBase64String(imageBytes),
                X = 10 + (selectedNote.Images.Count * 10),
                Y = 10 + (selectedNote.Images.Count * 10),
                Width = 120,
                Height = 120
            };

            selectedNote.Images.Add(new NoteImageViewModel(image));

            _viewModel.SaveData();
            _viewModel.SelectImageModeCommand.Execute(null);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"画像を追加できませんでした。\n\n{ex.Message}",
                "エラー",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private void ExitButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        Close();
    }

    private void CanvasWindow_KeyDown(
        object sender,
        KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            Close();
            e.Handled = true;
        }
    }

    private void CanvasWindow_Closing(
        object? sender,
        System.ComponentModel.CancelEventArgs e)
    {
        FinishNoteDrag();

        foreach (var note in _notes)
        {
            note.Control.SaveDrawing();

            note.Control.HeaderDragRequested -=
                NoteControl_HeaderDragRequested;

            note.Control.CloseRequested -=
                NoteControl_CloseRequested;

            note.Control.PreviewMouseLeftButtonDown -=
                NoteControl_PreviewMouseLeftButtonDown;
        }

        NotesCanvas.Children.Clear();
        _resizeThumbs.Clear();

        ExitRequested?.Invoke(this, EventArgs.Empty);
    }
}
