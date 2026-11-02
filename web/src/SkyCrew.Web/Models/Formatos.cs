using System.Globalization;

namespace SkyCrew.Web.Models;

/// <summary>
/// Como a tela mostra datas, dinheiro e CPF.
/// A API trabalha em UTC; a tela usa o horário de Brasília. O Brasil não tem
/// horário de verão desde 2019, então o fuso é fixo em UTC-3 (igual ao
/// HorarioBrasilia da API).
/// </summary>
public static class Formatos
{
    public static readonly CultureInfo PtBr = new("pt-BR");
    private static readonly TimeSpan Fuso = TimeSpan.FromHours(-3);

    /// <summary>UTC -> Brasília (para mostrar e para preencher o formulário).</summary>
    public static DateTime ParaBrasilia(DateTime utc)
        => DateTime.SpecifyKind(DateTime.SpecifyKind(utc, DateTimeKind.Utc) + Fuso, DateTimeKind.Unspecified);

    /// <summary>Horário digitado (Brasília) -> UTC, para mandar à API.</summary>
    public static DateTime ParaUtc(DateTime brasilia)
        => DateTime.SpecifyKind(DateTime.SpecifyKind(brasilia, DateTimeKind.Unspecified) - Fuso, DateTimeKind.Utc);

    /// <summary>Hoje no horário de Brasília.</summary>
    public static DateOnly HojeBrasilia() => DateOnly.FromDateTime(ParaBrasilia(DateTime.UtcNow));

    public static string DataHora(DateTime utc) => ParaBrasilia(utc).ToString("dd/MM/yyyy HH:mm", PtBr);

    public static string DataHora(DateTime? utc) => utc is null ? "-" : DataHora(utc.Value);

    public static string Dinheiro(decimal valor) => valor.ToString("C", PtBr);

    /// <summary>"00000000001" -> "000.000.000-01".</summary>
    public static string Cpf(string cpf)
        => cpf.Length == 11 ? $"{cpf[..3]}.{cpf[3..6]}.{cpf[6..9]}-{cpf[9..]}" : cpf;

    /// <summary>Classe CSS da etiqueta de status (voo, reserva ou conta).</summary>
    public static string ClasseStatus(string status) => status switch
    {
        StatusVoo.Programado or StatusReserva.Confirmada or StatusConta.Ativo => "etiqueta etiqueta-ok",
        StatusVoo.Embarque => "etiqueta etiqueta-info",
        StatusVoo.Atrasado or StatusConta.Pendente => "etiqueta etiqueta-alerta",
        StatusVoo.Cancelado or StatusReserva.Cancelada or StatusConta.Bloqueado => "etiqueta etiqueta-erro",
        _ => "etiqueta"
    };
}
