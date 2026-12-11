namespace Contatos.Application.DTOs;

// O que ENVIAMOS no POST e no PUT (sem Id)
public class ContatoRequestDto
{
    public string Nome { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string? Email { get; set; }
}
