using Contatos.Domain.Entities;

namespace Contatos.Application.Interfaces;

public interface IContatoService
{
    Task<List<Contato>> ObterTodosAsync();
    Task<Contato?> ObterPorIdAsync(int id);
    Task<Contato> CriarAsync(Contato contato);
    Task AtualizarAsync(Contato contato);
    Task DeletarAsync(int id);
}
