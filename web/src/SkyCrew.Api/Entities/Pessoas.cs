using SkyCrew.Api.Comum;

namespace SkyCrew.Api.Entities;

/// <summary>
/// Tabela Passageiro. Nome fictício, ex: "Ana Teste Souza"; CPF de teste em
/// sequência, ex: "00000000001" (RN-13). Sem raça, etnia, religião ou origem (RN-21).
/// </summary>
public class Passageiro
{
    public const int TamanhoNome = 150;

    /// <summary>Usado só pelo EF Core ao ler do banco.</summary>
    private Passageiro() { }

    /// <summary>
    /// "internal": só o <see cref="Usuario.CriarPassageiro"/> cria um passageiro,
    /// porque passageiro sem usuário (sem login) não existe.
    /// </summary>
    internal Passageiro(Usuario usuario, string nome, string? nomeSocial, string cpf)
    {
        Usuario = usuario;
        // Aceita "000.000.000-01" ou "00000000001" e guarda só os números.
        Cpf = Regras.NormalizarCpf(cpf) ?? throw new DadoInvalidoException("CPF inválido.", nameof(cpf));
        AlterarNomes(nome, nomeSocial);
        Ativo = true;
    }

    public int Id { get; private set; }
    public int UsuarioId { get; private set; }
    public string Nome { get; private set; } = "";
    public string? NomeSocial { get; private set; }
    public string Cpf { get; private set; } = "";
    public bool Ativo { get; private set; }

    public Usuario Usuario { get; private set; } = null!;

    /// <summary>
    /// O próprio passageiro troca o nome e o nome social (PUT /passageiros/me).
    /// O CPF não muda depois do cadastro. Nome social vazio vira "sem nome social" (RN-20).
    /// </summary>
    public void AlterarNomes(string nome, string? nomeSocial)
    {
        Nome = Validar.Texto(nome, TamanhoNome, nameof(nome), "Informe o nome.");
        NomeSocial = Validar.TextoOpcional(nomeSocial, TamanhoNome, nameof(nomeSocial));
    }
}

/// <summary>Tabela Funcionario. Nome fictício, ex: "Bruno Teste Lima".</summary>
public class Funcionario
{
    public const int TamanhoNome = 150;
    public const int TamanhoCargo = 60;
    public const int TamanhoMatricula = 20;

    /// <summary>Usado só pelo EF Core ao ler do banco.</summary>
    private Funcionario() { }

    /// <summary>"internal": só o <see cref="Usuario.CriarFuncionario"/> cria um funcionário.</summary>
    internal Funcionario(Usuario usuario, string nome, string cargo, string matricula)
    {
        Usuario = usuario;
        AlterarDados(nome, cargo, matricula);
        Ativo = true;
    }

    public int Id { get; private set; }
    public int UsuarioId { get; private set; }
    public string Nome { get; private set; } = "";
    public string Cargo { get; private set; } = "";
    public string Matricula { get; private set; } = "";
    public bool Ativo { get; private set; }

    public Usuario Usuario { get; private set; } = null!;

    /// <summary>Troca nome, cargo e matrícula (PUT /funcionarios/{id}). O perfil muda no <see cref="Usuario"/>.</summary>
    public void AlterarDados(string nome, string cargo, string matricula)
    {
        Nome = Validar.Texto(nome, TamanhoNome, nameof(nome), "Informe o nome.");
        Cargo = Validar.Texto(cargo, TamanhoCargo, nameof(cargo), "Informe o cargo.");
        Matricula = Validar.Texto(matricula, TamanhoMatricula, nameof(matricula), "Informe a matrícula.");
    }

    /// <summary>Desativar o funcionário impede o login dele (<see cref="Usuario.ContaAtiva"/>).</summary>
    public void AlterarAtivo(bool ativo) => Ativo = ativo;
}
