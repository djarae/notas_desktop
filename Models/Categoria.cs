namespace notas_desktop.Models;

public class Categoria
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int NotasCount { get; set; }
}
