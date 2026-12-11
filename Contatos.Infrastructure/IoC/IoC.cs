using Contatos.Application.Interfaces;
using Contatos.Infrastructure.Services;

namespace Contatos.Infrastructure.IoC;

public static class IoC
{
    private static ApiClient? _api;

    private static ApiClient Api =>
        _api ?? throw new InvalidOperationException(
            "Chame IoC.Configure antes de criar os serviços.");

    // Chamado uma vez no Program.cs, com os dados do appsettings.json
    public static void Configure(string baseUrl, int timeoutSegundos)
    {
        _api = new ApiClient(baseUrl, timeoutSegundos);
    }

    public static IContatoService ContatoService()
    {
        return new ContatoService(Api);
    }
}
