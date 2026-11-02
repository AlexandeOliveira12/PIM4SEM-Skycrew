namespace SkyCrew.Web.Models;

// Valores fixos do contrato (docs/api-contract.md, "Valores fixos"),
// textos exatos iguais aos da API e do banco.

public static class StatusVoo
{
    public const string Programado = "Programado";
    public const string Embarque = "Embarque";
    public const string Atrasado = "Atrasado";
    public const string Cancelado = "Cancelado";
    public const string Concluido = "Concluído";

    public static readonly string[] Todos = [Programado, Embarque, Atrasado, Cancelado, Concluido];

    /// <summary>Voo que ainda aceita reserva (RN-04): não cancelado nem concluído.</summary>
    public static bool Aberto(string status) => status is not (Cancelado or Concluido);
}

public static class StatusReserva
{
    public const string Confirmada = "Confirmada";
    public const string Cancelada = "Cancelada";

    public static readonly string[] Todos = [Confirmada, Cancelada];
}

public static class StatusConta
{
    public const string Pendente = "Pendente";
    public const string Ativo = "Ativo";
    public const string Bloqueado = "Bloqueado";
}

public static class FormasPagamento
{
    public static readonly string[] Todas = ["Pix", "Cartão de crédito", "Cartão de débito"];
}
