namespace Contatos.Application.DTOs;

// O que a API DEVOLVE (tem Id)
public class ContatoDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string? Email { get; set; }
}
