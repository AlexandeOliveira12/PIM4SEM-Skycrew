namespace SkyCrew.Api.Comum;

/// <summary>
/// O banco e a API trabalham em UTC (contrato, "Datas"). Filtros por dia
/// (ex: ?data=2026-10-20 e o dashboard) usam o dia de Brasília. O Brasil não
/// tem horário de verão desde 2019, então o fuso é fixo em UTC-3.
/// </summary>
public static class HorarioBrasilia
{
    private static readonly TimeSpan Fuso = TimeSpan.FromHours(-3);

    /// <summary>Início do dia de Brasília, em UTC (ex: 20/10 00:00 em Brasília = 20/10 03:00 UTC).</summary>
    public static DateTime InicioDoDiaUtc(DateOnly dia)
        => DateTime.SpecifyKind(dia.ToDateTime(TimeOnly.MinValue) - Fuso, DateTimeKind.Utc);

    /// <summary>Que dia é hoje em Brasília.</summary>
    public static DateOnly Hoje(DateTimeOffset agoraUtc)
        => DateOnly.FromDateTime(agoraUtc.ToOffset(Fuso).DateTime);
}
