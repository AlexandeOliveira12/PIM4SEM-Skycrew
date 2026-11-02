namespace SkyCrew.Web.Models;

/// <summary>
/// Os 7 perfis fixos (docs/api-contract.md, "Valores fixos"), iguais aos da API.
/// No Web servem só para mostrar ou esconder partes da tela: quem decide se
/// pode é sempre a API (RN-16). As listas abaixo copiam a coluna "Quem" do contrato.
/// </summary>
public static class Perfis
{
    public const string Passageiro = "Passageiro";
    public const string Atendente = "Atendente";
    public const string Operacoes = "Operações";
    public const string Administrativo = "Administrativo";
    public const string Financeiro = "Financeiro";
    public const string Diretoria = "Diretoria";
    public const string Administrador = "Administrador"; // TI

    /// <summary>Perfis de funcionário (o que o cadastro de funcionários aceita).</summary>
    public static readonly string[] Funcionarios = [Atendente, Operacoes, Administrativo, Financeiro, Diretoria, Administrador];

    // Quem vê (GET) e quem altera (POST, PUT, PATCH) cada módulo.
    public const string Dashboard = $"{Operacoes},{Financeiro},{Diretoria},{Administrador}";
    public const string VerAeronaves = $"{Atendente},{Operacoes},{Administrativo},{Diretoria},{Administrador}";
    public const string EditarOperacao = $"{Operacoes},{Administrador}";             // aeronaves, rotas, voos
    public const string VerReservas = $"{Atendente},{Operacoes},{Administrativo},{Financeiro},{Diretoria},{Administrador}";
    public const string FazerReserva = $"{Atendente},{Administrador}";               // criar e cancelar pelo Web
    public const string VerPassageiros = $"{Atendente},{Administrativo},{Administrador}";
    public const string VerFuncionarios = $"{Administrativo},{Diretoria},{Administrador}";
    public const string EditarFuncionarios = $"{Administrativo},{Administrador}";
    public const string Administracao = Administrador;
}
