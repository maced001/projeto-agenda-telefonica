using System.Text.Json;

namespace Contatos.UI.Helpers;

// Lê o appsettings.json ao abrir o app.
public class ConfiguracaoApp
{
    public string BaseUrl { get; private set; } = string.Empty;
    public int TimeoutSegundos { get; private set; } = 30;

    public static ConfiguracaoApp Carregar()
    {
        string caminho = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (!File.Exists(caminho))
            throw new InvalidOperationException(
                "Arquivo de configuração não encontrado: appsettings.json.\n" +
                "Marque-o como 'Copiar se for mais novo' nas Propriedades.");

        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(caminho));

            if (!doc.RootElement.TryGetProperty("Api", out var api) ||
                !api.TryGetProperty("BaseUrl", out var url) ||
                string.IsNullOrWhiteSpace(url.GetString()))
            {
                throw new InvalidOperationException(
                    "O appsettings.json precisa ter \"Api\": { \"BaseUrl\": \"...\" }.");
            }

            int timeout = api.TryGetProperty("TimeoutSegundos", out var t) && t.TryGetInt32(out var valor) && valor > 0
                ? valor
                : 30;

            string baseUrl = url.GetString()!.Trim();
            if (!baseUrl.EndsWith('/'))
                baseUrl += "/";

            return new ConfiguracaoApp { BaseUrl = baseUrl, TimeoutSegundos = timeout };
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException("O appsettings.json está com o JSON inválido: " + ex.Message);
        }
    }
}
