namespace StickItUp.Models;

public class Note
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Text { get; set; } = "";

    public NoteColor? Color { get; set; }
    
    public string DrawingData { get; set; } = "";

    public double X { get; set; } = 300;
    public double Y { get; set; } = 200;
    public double Width { get; set; } = 250;
    public double Height { get; set; } = 220;
}