using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Contatos.Application.DTOs;

namespace Contatos.Infrastructure.Services;

// O ÚNICO lugar que faz HTTP. Converte JSON e transforma qualquer falha em ApiException.
public class ApiClient
{
    private static readonly JsonSerializerOptions OpcoesJson = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase // envia nome/telefone/email, como a API espera
    };

    private readonly HttpClient _http;

    public ApiClient(string baseUrl, int timeoutSegundos)
    {
        _http = new HttpClient
        {
            BaseAddress = new Uri(baseUrl),
            Timeout = TimeSpan.FromSeconds(timeoutSegundos)
        };
    }

    // GET que devolve o objeto; qualquer erro (inclusive 404) vira ApiException.
    public async Task<T?> GetAsync<T>(string rota)
    {
        using var resposta = await EnviarAsync(() => _http.GetAsync(rota));
        await GarantirSucessoAsync(resposta);
        return await LerCorpoAsync<T>(resposta);
    }

    // GET que devolve null quando a API responde 404 (ex.: contato inexistente).
    public async Task<T?> GetOuNuloAsync<T>(string rota) where T : class
    {
        using var resposta = await EnviarAsync(() => _http.GetAsync(rota));
        if (resposta.StatusCode == HttpStatusCode.NotFound)
            return null;

        await GarantirSucessoAsync(resposta);
        return await LerCorpoAsync<T>(resposta);
    }

    public async Task<T?> PostAsync<T>(string rota, object corpo)
    {
        using var resposta = await EnviarAsync(() => _http.PostAsJsonAsync(rota, corpo, OpcoesJson));
        await GarantirSucessoAsync(resposta);
        return await LerCorpoAsync<T>(resposta);
    }

    public async Task PutAsync(string rota, object corpo)
    {
        using var resposta = await EnviarAsync(() => _http.PutAsJsonAsync(rota, corpo, OpcoesJson));
        await GarantirSucessoAsync(resposta);
    }

    public async Task DeleteAsync(string rota)
    {
        using var resposta = await EnviarAsync(() => _http.DeleteAsync(rota));
        await GarantirSucessoAsync(resposta);
    }

    // ---------- Auxiliares ----------

    private static async Task<HttpResponseMessage> EnviarAsync(Func<Task<HttpResponseMessage>> envio)
    {
        try
        {
            return await envio();
        }
        catch (TaskCanceledException ex)
        {
            throw new ApiException("A API demorou demais para responder. Tente novamente.", null, ex);
        }
        catch (HttpRequestException ex)
        {
            throw new ApiException(
                "Não foi possível conectar à API. Verifique sua internet e a URL em appsettings.json.",
                null, ex);
        }
    }

    private static async Task<T?> LerCorpoAsync<T>(HttpResponseMessage resposta)
    {
        try
        {
            return await resposta.Content.ReadFromJsonAsync<T>(OpcoesJson);
        }
        catch (JsonException ex)
        {
            throw new ApiException("A API devolveu uma resposta em formato inesperado.", resposta.StatusCode, ex);
        }
    }

    private static async Task GarantirSucessoAsync(HttpResponseMessage resposta)
    {
        if (resposta.IsSuccessStatusCode)
            return;

        string mensagem = await MensagemDeErroAsync(resposta);
        throw new ApiException(mensagem, resposta.StatusCode);
    }

    private static async Task<string> MensagemDeErroAsync(HttpResponseMessage resposta)
    {
        try
        {
            var erro = await resposta.Content.ReadFromJsonAsync<ErrorDto>(OpcoesJson);
            if (!string.IsNullOrWhiteSpace(erro?.Erro))
                return erro.Erro;
        }
        catch (Exception)
        {
            // Corpo vazio ou fora do padrão { "erro": "..." }: usa a mensagem padrão abaixo.
        }

        return resposta.StatusCode switch
        {
            HttpStatusCode.BadRequest => "Dados inválidos. Confira os campos.",
            HttpStatusCode.NotFound => "Contato não encontrado.",
            HttpStatusCode.Conflict => "Já existe um contato com este telefone.",
            HttpStatusCode.InternalServerError => "Erro interno no servidor.",
            _ => $"A API recusou a operação (HTTP {(int)resposta.StatusCode})."
        };
    }
}
