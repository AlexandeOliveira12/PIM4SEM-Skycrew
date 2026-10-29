namespace SkyCrew.Api.Comum;

/// <summary>Resposta paginada de voos e reservas (contrato, "Regras gerais").</summary>
public sealed record Paginado<T>(IReadOnlyList<T> Itens, int Pagina, int Tamanho, int Total);

public sealed record Paginacao(int Pagina, int Tamanho)
{
    public int Pular => (Pagina - 1) * Tamanho;

    /// <summary>Padrão: página 1, tamanho 20. Máximo: 100.</summary>
    public static Paginacao De(int? pagina, int? tamanho)
    {
        var p = pagina ?? 1;
        var t = tamanho ?? 20;
        if (p < 1 || t < 1 || t > 100)
            throw ErroApi.Invalido("Paginação inválida: página a partir de 1 e tamanho de 1 a 100.");
        return new Paginacao(p, t);
    }
}
