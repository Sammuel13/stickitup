
using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using StickItUp.ViewModels;

namespace StickItUp.Views;

public partial class NoteWindow : Window
{
    private bool _initializing = true;

    private readonly NoteViewModel _viewModel;
    private readonly NoteControl _noteControl;

    public NoteWindow(NoteViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        _noteControl = new NoteControl(viewModel);

        NoteContentHost.Content = _noteControl;

        SubscribeNoteControlEvents();

        Width = viewModel.Width;
        Height = viewModel.Height;
        Left = viewModel.X;
        Top = viewModel.Y;

        SizeChanged += NoteWindow_SizeChanged;
        LocationChanged += NoteWindow_LocationChanged;
        Closing += NoteWindow_Closing;

        _initializing = false;
    }

    public NoteControl DetachNoteControl()
    {
        _noteControl.SaveDrawing();

        UnsubscribeNoteControlEvents();

        NoteContentHost.Content = null;

        return _noteControl;
    }

    public void RestoreNoteControl()
    {
        NoteContentHost.Content = _noteControl;

        SubscribeNoteControlEvents();
    }

    private void SubscribeNoteControlEvents()
    {
        _noteControl.HeaderDragRequested +=
            NoteContent_HeaderDragRequested;

        _noteControl.CloseRequested +=
            NoteContent_CloseRequested;
    }

    private void UnsubscribeNoteControlEvents()
    {
        _noteControl.HeaderDragRequested -=
            NoteContent_HeaderDragRequested;

        _noteControl.CloseRequested -=
            NoteContent_CloseRequested;
    }

    private void NoteContent_HeaderDragRequested(
        object? sender,
        MouseButtonEventArgs e)
    {
        if (e.LeftButton != MouseButtonState.Pressed)
            return;

        try
        {
            DragMove();
        }
        catch (InvalidOperationException)
        {
            // Ignore interrupted drag operations.
        }
    }

    private void NoteContent_CloseRequested(
        object? sender,
        RoutedEventArgs e)
    {
        Close();
    }

    private void NoteWindow_Closing(
        object? sender,
        CancelEventArgs e)
    {
        _noteControl.SaveDrawing();
    }

    private void ResizeThumb_DragDelta(
        object sender,
        DragDeltaEventArgs e)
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
        object? sender,
        SizeChangedEventArgs e)
    {
        if (_initializing)
            return;

        _viewModel.Width = Width;
        _viewModel.Height = Height;
    }

    private void NoteWindow_LocationChanged(
        object? sender,
        EventArgs e)
    {
        if (_initializing)
            return;

        _viewModel.X = Left;
        _viewModel.Y = Top;
    }
}
