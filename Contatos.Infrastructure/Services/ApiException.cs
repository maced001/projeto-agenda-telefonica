using System.Net;

namespace Contatos.Infrastructure.Services;

// Erro da API (ou de conexão) com mensagem amigável, pronta para o MessageBox.
public class ApiException : Exception
{
    public HttpStatusCode? StatusCode { get; }

    public ApiException(string mensagem, HttpStatusCode? statusCode = null, Exception? inner = null)
        : base(mensagem, inner)
    {
        StatusCode = statusCode;
    }
}
