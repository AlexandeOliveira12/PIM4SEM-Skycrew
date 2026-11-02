using System.Net.Http.Json;
using SkyCrew.Web.Models;

namespace SkyCrew.Web.Services;

// Clientes HTTP dos cadastros, um por módulo (web/CLAUDE.md, "Convenções").
// Rotas e perfis em docs/api-contract.md. async/await do início ao fim,
// sem .Result (PANET, Aula 3, seção 7.1). Erro da API vira FalhaApi.

public sealed class AeronavesApi(HttpClient http)
{
    public async Task<IReadOnlyList<AeronaveDto>> ListarAsync(bool ativo = true)
        => await (await http.GetAsync($"api/v1/aeronaves?ativo={Bool(ativo)}")).LerAsync<List<AeronaveDto>>();

    public async Task<AeronaveDto> CriarAsync(AeronaveFormulario f)
        => await (await http.PostAsJsonAsync("api/v1/aeronaves", Corpo(f))).LerAsync<AeronaveDto>();

    public async Task<AeronaveDto> AlterarAsync(int id, AeronaveFormulario f)
        => await (await http.PutAsJsonAsync($"api/v1/aeronaves/{id}", Corpo(f))).LerAsync<AeronaveDto>();

    public async Task AlterarAtivoAsync(int id, bool ativo)
        => await (await http.PatchAsJsonAsync($"api/v1/aeronaves/{id}/ativo", new { ativo })).GarantirSucessoAsync();

    private static object Corpo(AeronaveFormulario f)
        => new { prefixo = f.Prefixo.Trim().ToUpperInvariant(), modelo = f.Modelo.Trim(), capacidade = f.Capacidade };

    internal static string Bool(bool valor) => valor ? "true" : "false";
}

public sealed class RotasApi(HttpClient http)
{
    public async Task<IReadOnlyList<RotaDto>> ListarAsync(bool ativo = true)
        => await (await http.GetAsync($"api/v1/rotas?ativo={AeronavesApi.Bool(ativo)}")).LerAsync<List<RotaDto>>();

    public async Task<IReadOnlyList<DestinoDto>> ListarDestinosAsync()
        => await (await http.GetAsync("api/v1/destinos")).LerAsync<List<DestinoDto>>();

    public async Task<RotaDto> CriarAsync(RotaFormulario f)
        => await (await http.PostAsJsonAsync("api/v1/rotas", Corpo(f))).LerAsync<RotaDto>();

    public async Task<RotaDto> AlterarAsync(int id, RotaFormulario f)
        => await (await http.PutAsJsonAsync($"api/v1/rotas/{id}", Corpo(f))).LerAsync<RotaDto>();

    public async Task AlterarAtivoAsync(int id, bool ativo)
        => await (await http.PatchAsJsonAsync($"api/v1/rotas/{id}/ativo", new { ativo })).GarantirSucessoAsync();

    private static object Corpo(RotaFormulario f)
        => new { cidadeOrigem = f.CidadeOrigem.Trim(), destinoId = f.DestinoId, precoBase = f.PrecoBase };
}

public sealed class PassageirosApi(HttpClient http)
{
    /// <summary>Busca por CPF (com ou sem pontos) ou parte do nome.</summary>
    public async Task<IReadOnlyList<PassageiroDto>> BuscarAsync(string? cpf, string? nome, bool ativo = true)
    {
        var url = $"api/v1/passageiros?ativo={AeronavesApi.Bool(ativo)}"
            + Parametro("cpf", cpf) + Parametro("nome", nome);
        return await (await http.GetAsync(url)).LerAsync<List<PassageiroDto>>();
    }

    internal static string Parametro(string nome, string? valor)
        => string.IsNullOrWhiteSpace(valor) ? "" : $"&{nome}={Uri.EscapeDataString(valor.Trim())}";
}

public sealed class FuncionariosApi(HttpClient http)
{
    public async Task<IReadOnlyList<FuncionarioDto>> ListarAsync(string? cargo, bool ativo = true)
        => await (await http.GetAsync($"api/v1/funcionarios?ativo={AeronavesApi.Bool(ativo)}"
            + PassageirosApi.Parametro("cargo", cargo))).LerAsync<List<FuncionarioDto>>();

    public async Task<FuncionarioDto> CriarAsync(FuncionarioFormulario f)
        => await (await http.PostAsJsonAsync("api/v1/funcionarios", new
        {
            nome = f.Nome.Trim(), cargo = f.Cargo.Trim(), matricula = f.Matricula.Trim(),
            email = f.Email.Trim(), perfil = f.Perfil
        })).LerAsync<FuncionarioDto>();

    public async Task<FuncionarioDto> AlterarAsync(int id, FuncionarioFormulario f)
        => await (await http.PutAsJsonAsync($"api/v1/funcionarios/{id}", new
        {
            nome = f.Nome.Trim(), cargo = f.Cargo.Trim(), matricula = f.Matricula.Trim(), perfil = f.Perfil
        })).LerAsync<FuncionarioDto>();

    public async Task AlterarAtivoAsync(int id, bool ativo)
        => await (await http.PatchAsJsonAsync($"api/v1/funcionarios/{id}/ativo", new { ativo })).GarantirSucessoAsync();
}

/// <summary>Área administrativa (TI): bloquear ou desbloquear uma conta.</summary>
public sealed class UsuariosApi(HttpClient http)
{
    public async Task AlterarStatusAsync(int usuarioId, string status)
        => await (await http.PatchAsJsonAsync($"api/v1/usuarios/{usuarioId}/status", new { status })).GarantirSucessoAsync();
}
