namespace SkyCrew.Web.Models;

// Objetos do contrato (docs/api-contract.md) que o Web usa. Os nomes seguem
// a API; o JSON vem em camelCase e o System.Text.Json converte sozinho.
// DTO como record (PANET, Aula 2, seção 4). Campos que a tela não usa ficam
// de fora: o leitor de JSON ignora o que não conhece.
// Datas chegam em UTC; a tela mostra no horário de Brasília (Horario.cs).

/// <summary>Resposta do login concluído (/auth/mfa): { id, nome, perfil }.</summary>
public sealed record UsuarioResumo(int Id, string Nome, string Perfil);

/// <summary>Corpo de todo erro da API: { "mensagem": "..." }.</summary>
public sealed record MensagemErro(string? Mensagem);

/// <summary>Resposta paginada (voos e reservas): { itens, pagina, tamanho, total }.</summary>
public sealed record Paginado<T>(IReadOnlyList<T> Itens, int Pagina, int Tamanho, int Total)
{
    public int TotalPaginas => Tamanho <= 0 ? 1 : Math.Max(1, (int)Math.Ceiling(Total / (double)Tamanho));
}

// ------------------------------------------------------------------ Dashboard

/// <summary>GET /dashboard. Cada parte vem null quando o perfil não a recebe (RN-16).</summary>
public sealed record DashboardDto(OperacaoDto? Operacao, FinanceiroDto? Financeiro);

public sealed record OperacaoDto(int VoosDoDia, int VoosAtrasadosOuCancelados, int PassageirosCadastrados);

/// <summary>Gastos e resultado vêm null até o item 19 (se der tempo).</summary>
public sealed record FinanceiroDto(int Vendas, decimal Receitas, decimal? Gastos, decimal? Resultado);

// ------------------------------------------------------------------ Cadastros

public sealed record AeronaveDto(int Id, string Prefixo, string Modelo, int Capacidade, bool Ativo);

public sealed record DestinoDto(int Id, string Cidade, string? TextoCultura, bool Ativo);

public sealed record RotaDto(int Id, string CidadeOrigem, int DestinoId, string CidadeDestino, decimal PrecoBase, bool Ativo);

/// <summary>CPF vem só com números (ex: "00000000001"); a tela formata.</summary>
public sealed record PassageiroDto(int Id, string Nome, string? NomeSocial, string Cpf, string Email, bool Ativo,
    int UsuarioId, string StatusConta);

public sealed record FuncionarioDto(int Id, string Nome, string Cargo, string Matricula, string Email, string Perfil, bool Ativo,
    int UsuarioId, string StatusConta);

// ------------------------------------------------------------------ Voos e reservas

public sealed record VooResumoDto(int Id, string Numero, string Origem, string Destino,
    DateTime Partida, DateTime Chegada, string Status, int LugaresDisponiveis);

public sealed record AeronaveDoVooDto(int Id, string Prefixo, string Modelo, int Capacidade);

public sealed record VooDetalheDto(int Id, string Numero, RotaDto Rota, AeronaveDoVooDto Aeronave,
    DateTime Partida, DateTime Chegada, string Status, int LugaresDisponiveis, string? CulturaDestino);

public sealed record ReservaDto(int Id, int VooId, string NumeroVoo, string Origem, string Destino,
    DateTime Partida, int PassageiroId, string NomePassageiro, decimal Valor, string FormaPagamento,
    string Status, DateTime CriadaEm, DateTime? CanceladaEm, DateTime? CheckinEm);
