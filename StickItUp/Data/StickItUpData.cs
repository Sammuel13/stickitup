namespace StickItUp.Data;

public class StickItUpData
{
    public List<PaletteData> Palettes { get; set; } = new();
    public List<NoteData> Notes { get; set; } = new();

    public Guid? SelectedPaletteId { get; set; }
    public Guid? SelectedColorId { get; set; }
}

public class PaletteData
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public List<ColorData> Colors { get; set; } = new();
}

public class ColorData
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public string Hex { get; set; } = "";
}

public class NoteData
{
    public Guid Id { get; set; }

    public string Text { get; set; } = "";

    public Guid? ColorId { get; set; }

    public string DrawingData { get; set; } = "";

    public List<NoteImageData> Images { get; set; } = new();

    public double X { get; set; } = 300;
    public double Y { get; set; } = 200;
    public double Width { get; set; } = 260;
    public double Height { get; set; } = 220;
}

public class NoteImageData
{
    public Guid Id { get; set; }

    public string ImageData { get; set; } = "";

    public double X { get; set; }
    public double Y { get; set; }

    public double Width { get; set; } = 100;
    public double Height { get; set; } = 100;
}