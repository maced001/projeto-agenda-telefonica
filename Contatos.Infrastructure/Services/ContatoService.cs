using Contatos.Application.DTOs;
using Contatos.Application.Interfaces;
using Contatos.Domain.Entities;

namespace Contatos.Infrastructure.Services;

public class ContatoService : IContatoService
{
    private const string Rota = "api/contatos";

    private readonly ApiClient _api;

    public ContatoService(ApiClient api)
    {
        _api = api;
    }

    public async Task<List<Contato>> ObterTodosAsync()
    {
        var dtos = await _api.GetAsync<List<ContatoDto>>(Rota);
        return dtos?.Select(ParaEntidade).ToList() ?? new List<Contato>();
    }

    public async Task<Contato?> ObterPorIdAsync(int id)
    {
        var dto = await _api.GetOuNuloAsync<ContatoDto>($"{Rota}/{id}");
        return dto == null ? null : ParaEntidade(dto);
    }

    public async Task<Contato> CriarAsync(Contato contato)
    {
        var corpo = ParaRequest(contato);
        var dto = await _api.PostAsync<ContatoDto>(Rota, corpo);
        return ParaEntidade(dto ?? throw new ApiException("A API não devolveu o contato cadastrado."));
    }

    public async Task AtualizarAsync(Contato contato)
    {
        await _api.PutAsync($"{Rota}/{contato.Id}", ParaRequest(contato));
    }

    public async Task DeletarAsync(int id)
    {
        await _api.DeleteAsync($"{Rota}/{id}");
    }

    // ---------- Conversões (DTO <-> Entidade) ----------
    private static Contato ParaEntidade(ContatoDto dto)
    {
        return new Contato
        {
            Id = dto.Id, Nome = dto.Nome,
            Telefone = dto.Telefone, Email = dto.Email
        };
    }

    private static ContatoRequestDto ParaRequest(Contato c)
    {
        return new ContatoRequestDto
        {
            Nome = c.Nome, Telefone = c.Telefone, Email = c.Email
        };
    }
}
