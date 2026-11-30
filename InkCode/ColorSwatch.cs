using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace InkCode;

public class ColorSwatch
{
    public ColorSwatch(string name, Color color)
    {
        Name = name;
        Color = color;
        Brush = new SolidColorBrush(color);
    }

    public string Name { get; set; }
    public Color Color { get; set; }
    public SolidColorBrush Brush { get; set; }
}