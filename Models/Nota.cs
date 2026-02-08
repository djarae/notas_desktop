namespace notas_desktop.Models;

public class Nota
{
    public int Id { get; set; }
    public string Contenido { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; }
    public DateTime FechaModificacion { get; set; }
    public int? CategoriaId { get; set; }
    public string? CategoriaNombre { get; set; }
}
