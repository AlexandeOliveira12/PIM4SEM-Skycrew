using System.ComponentModel.DataAnnotations;
using SkyCrew.Api.Comum;

namespace SkyCrew.Api.Contratos;

// Voos, reservas e dashboard (docs/api-contract.md).

// ---------------------------------------------------------------- Voos

public sealed class VooRequest
{
    [Required(ErrorMessage = "Informe o número do voo.")]
    [StringLength(10, ErrorMessage = "O número do voo pode ter até 10 caracteres.")]
    public string? Numero { get; init; }

    [Required(ErrorMessage = "Informe a rota.")]
    [Range(1, int.MaxValue, ErrorMessage = "Rota inválida.")]
    public int? RotaId { get; init; }

    [Required(ErrorMessage = "Informe a aeronave.")]
    [Range(1, int.MaxValue, ErrorMessage = "Aeronave inválida.")]
    public int? AeronaveId { get; init; }

    /// <summary>ISO 8601 em UTC, ex: "2026-10-20T13:00:00Z".</summary>
    [Required(ErrorMessage = "Informe o horário de partida.")]
    public DateTime? Partida { get; init; }

    [Required(ErrorMessage = "Informe o horário de chegada.")]
    public DateTime? Chegada { get; init; }
}

/// <summary>
/// Dados de um voo já validados e limpos, prontos para a procedure
/// (usp_CadastrarVoo e usp_AlterarVoo). Criado por <see cref="VooMapper.ParaDados"/>.
/// Usa argumentos nomeados na criação para não trocar partida por chegada
/// por engano (Aula 2, seção 6.2).
/// </summary>
public sealed record DadosVoo(string Numero, int RotaId, int AeronaveId, DateTime Partida, DateTime Chegada);

public sealed class StatusVooRequest
{
    [Required(ErrorMessage = "Informe o status.")]
    [UmDosValores(StatusVoo.Programado, StatusVoo.Embarque, StatusVoo.Atrasado, StatusVoo.Cancelado,
        StatusVoo.Concluido, ErrorMessage = "Status do voo inválido.")]
    public string? Status { get; init; }
}

/// <summary>Item da lista GET /voos.</summary>
public sealed record VooResumoDto(int Id, string Numero, string Origem, string Destino,
    DateTime Partida, DateTime Chegada, string Status, int LugaresDisponiveis);

public sealed record AeronaveDoVooDto(int Id, string Prefixo, string Modelo, int Capacidade);

/// <summary>GET /voos/{id}: voo com rota, aeronave e cultura do destino (RN-19).</summary>
public sealed record VooDetalheDto(int Id, string Numero, RotaDto Rota, AeronaveDoVooDto Aeronave,
    DateTime Partida, DateTime Chegada, string Status, int LugaresDisponiveis, string? CulturaDestino);

public sealed record VooStatusDto(string Status, DateTime Partida, DateTime Chegada);

public sealed record FiltroVoos(string? Origem, string? Destino, DateOnly? Data, string? Status);

// ---------------------------------------------------------------- Reservas

public sealed class ReservaRequest
{
    [Required(ErrorMessage = "Informe o voo.")]
    [Range(1, int.MaxValue, ErrorMessage = "Voo inválido.")]
    public int? VooId { get; init; }

    [Required(ErrorMessage = "Informe a forma de pagamento.")]
    [UmDosValores(FormasPagamento.Pix, FormasPagamento.CartaoCredito, FormasPagamento.CartaoDebito,
        ErrorMessage = "Forma de pagamento inválida.")]
    public string? FormaPagamento { get; init; }

    /// <summary>Só o atendente (ou o TI) envia. O passageiro usa o do token.</summary>
    [Range(1, int.MaxValue, ErrorMessage = "Passageiro inválido.")]
    public int? PassageiroId { get; init; }
}

/// <summary>
/// Reserva. Além dos campos do contrato (id, vooId, passageiroId, valor,
/// formaPagamento, status, checkinEm), traz os dados do voo e o nome do
/// passageiro, para as telas não precisarem de outra chamada.
/// </summary>
public sealed record ReservaDto(int Id, int VooId, string NumeroVoo, string Origem, string Destino,
    DateTime Partida, int PassageiroId, string NomePassageiro, decimal Valor, string FormaPagamento,
    string Status, DateTime CriadaEm, DateTime? CanceladaEm, DateTime? CheckinEm);

public sealed record FiltroReservas(int? VooId, int? PassageiroId, string? Status);

// ---------------------------------------------------------------- Dashboard

/// <summary>
/// GET /dashboard. Operações recebe só "operacao", Financeiro só "financeiro"
/// (RN-16). Campos ainda não feitos vêm null (contrato, "Escopo das rotas").
/// </summary>
public sealed record DashboardDto(OperacaoDto? Operacao, FinanceiroDto? Financeiro);

public sealed record OperacaoDto(int VoosDoDia, object? ReservasPorVoo, int VoosAtrasadosOuCancelados, int PassageirosCadastrados);

public sealed record FinanceiroDto(int Vendas, decimal Receitas, decimal? Gastos, decimal? Resultado);
