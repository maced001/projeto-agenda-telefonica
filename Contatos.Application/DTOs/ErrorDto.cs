namespace Contatos.Application.DTOs;

// A API responde erros assim: { "erro": "mensagem" }
public class ErrorDto
{
    public string? Erro { get; set; }
}
