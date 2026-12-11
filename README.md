# Agenda Telefônica em camadas (Windows Forms, .NET 8)

CRUD de contatos consumindo uma API REST. Segue o manual do Senac (Desenvolvimento Desktop com C#).

## Estrutura

| Projeto | Responsabilidade |
|---|---|
| `Contatos.Domain` | Entidade `Contato` |
| `Contatos.Application` | DTOs (`ContatoDto`, `ContatoRequestDto`, `ErrorDto`) e o contrato `IContatoService` |
| `Contatos.Infrastructure` | `ApiClient` (HTTP), `ApiException`, `ContatoService` e `IoC` |
| `Contatos.UI` | `appsettings.json`, `ConfiguracaoApp`, `Program` e a tela `frmContatos` |

Dependências: UI → Application + Infrastructure; Infrastructure → Application; Application → Domain.

## Como executar
1. Abra `Contatos.sln` no Visual Studio 2022 (carga "Desenvolvimento para desktop com .NET").
2. Defina `Contatos.UI` como projeto de inicialização.
3. Compile (Ctrl + Shift + B) e execute (F5).

A URL da API fica em `Contatos.UI/appsettings.json` (copiado para a saída com "Copiar se for mais novo").
A primeira chamada pode demorar alguns segundos, pois o servidor da API "acorda" depois de um tempo parado.
