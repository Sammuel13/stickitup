namespace StickItUp.Models;

public class ColorPalette
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = "New Palette";

    public List<NoteColor> Colors { get; set; } = new();
}