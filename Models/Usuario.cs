namespace notas_desktop.Models;

public class Usuario
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public int TemaId { get; set; }
}
