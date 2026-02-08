using System.Windows.Media;
using notas_desktop.Models;

namespace notas_desktop.Services;

public class ThemeService
{
    public event Action? ThemeChanged;
    
    public Tema? CurrentTheme { get; private set; }

    public void ApplyTheme(Tema tema)
    {
        CurrentTheme = tema;
        ThemeChanged?.Invoke();
    }

    public SolidColorBrush GetPrimaryBrush()
    {
        return CreateBrush(CurrentTheme?.ColorPrimario ?? "#1E88E5");
    }

    public SolidColorBrush GetSecondaryBrush()
    {
        return CreateBrush(CurrentTheme?.ColorSecundario ?? "#BBDEFB");
    }

    public SolidColorBrush GetTextBrush()
    {
        return CreateBrush(CurrentTheme?.ColorTexto ?? "#FFFFFF");
    }

    private SolidColorBrush CreateBrush(string hex)
    {
        try
        {
            var color = (Color)ColorConverter.ConvertFromString(hex);
            return new SolidColorBrush(color);
        }
        catch
        {
            return new SolidColorBrush(Colors.Gray);
        }
    }
}
