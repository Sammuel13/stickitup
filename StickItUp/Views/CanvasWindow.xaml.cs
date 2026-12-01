
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using StickItUp.ViewModels;

namespace StickItUp.Views;

public partial class CanvasWindow : Window
{
    private readonly List<(NoteViewModel ViewModel, NoteControl Control)> _notes = new();

    private NoteControl? _draggingControl;

    private Point _dragStartPoint;
    private double _startX;
    private double _startY;

    public event EventHandler? ExitRequested;

    public CanvasWindow(
        IEnumerable<(NoteViewModel ViewModel, NoteControl Control)> notes)
    {
        InitializeComponent();

        foreach (var note in notes)
        {
            AddNote(note.ViewModel, note.Control);
        }
    }

    private void AddNote(
        NoteViewModel viewModel,
        NoteControl control)
    {
        control.Width = viewModel.Width;
        control.Height = viewModel.Height;

        Canvas.SetLeft(control, viewModel.X);
        Canvas.SetTop(control, viewModel.Y);

        Panel.SetZIndex(control, NotesCanvas.Children.Count);

        control.HeaderDragRequested += NoteControl_HeaderDragRequested;
        control.CloseRequested += NoteControl_CloseRequested;

        _notes.Add((viewModel, control));
        NotesCanvas.Children.Add(control);
    }

    // Move notes using their headers.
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

        var viewModel = (NoteViewModel)_draggingControl.DataContext;

        viewModel.X = newX;
        viewModel.Y = newY;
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

    // Remove a note when its close button is clicked.
    private void NoteControl_CloseRequested(
        object? sender,
        RoutedEventArgs e)
    {
        if (sender is not NoteControl control)
            return;

        NotesCanvas.Children.Remove(control);

        _notes.RemoveAll(note => note.Control == control);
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

    // Return all controls to their individual windows.
    private void CanvasWindow_Closing(
        object? sender,
        System.ComponentModel.CancelEventArgs e)
    {
        FinishNoteDrag();

        foreach (var note in _notes)
        {
            note.Control.HeaderDragRequested -=
                NoteControl_HeaderDragRequested;

            note.Control.CloseRequested -=
                NoteControl_CloseRequested;
        }

        NotesCanvas.Children.Clear();

        ExitRequested?.Invoke(this, EventArgs.Empty);
    }
}
