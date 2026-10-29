namespace SkyCrew.Api.Comum;

// Valores fixos do contrato (docs/api-contract.md, "Valores fixos").
// Os mesmos textos estão nos CHECK do banco (database/migrations/0001).

public static class Perfis
{
    public const string Passageiro = "Passageiro";
    public const string Atendente = "Atendente";
    public const string Operacoes = "Operações";
    public const string Administrativo = "Administrativo";
    public const string Financeiro = "Financeiro";
    public const string Diretoria = "Diretoria";
    public const string Administrador = "Administrador"; // TI

    public static readonly string[] Funcionarios =
        [Atendente, Operacoes, Administrativo, Financeiro, Diretoria, Administrador];
}

public static class StatusVoo
{
    public const string Programado = "Programado";
    public const string Embarque = "Embarque";
    public const string Atrasado = "Atrasado";
    public const string Cancelado = "Cancelado";
    public const string Concluido = "Concluído";

    public static readonly string[] Todos = [Programado, Embarque, Atrasado, Cancelado, Concluido];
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
    public const string Pix = "Pix";
    public const string CartaoCredito = "Cartão de crédito";
    public const string CartaoDebito = "Cartão de débito";
}

public static class Finalidades
{
    public const string Login = "Login";
    public const string Cadastro = "Cadastro";
    public const string PrimeiroAcesso = "PrimeiroAcesso";
    public const string TrocarSenha = "TrocarSenha";
    public const string TrocarEmail = "TrocarEmail";
}
