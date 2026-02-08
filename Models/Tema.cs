namespace notas_desktop.Models;

public class Tema
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string ColorPrimario { get; set; } = string.Empty;
    public string ColorSecundario { get; set; } = string.Empty;
    public string ColorTexto { get; set; } = string.Empty;
    public bool EsOscuro { get; set; }
}
