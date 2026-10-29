using SkyCrew.Api.Comum;

namespace SkyCrew.Api.Entities;

/// <summary>
/// Login de passageiros e funcionários (tabela Usuario, docs/07). Guarda o
/// e-mail, o hash da senha, o perfil (RN-16) e o controle de tentativas (RN-15).
/// </summary>
/// <remarks>
/// Todo usuário tem exatamente um cadastro ligado: um <see cref="Entities.Passageiro"/>
/// ou um <see cref="Entities.Funcionario"/>. Por isso o usuário é criado pelos
/// métodos de fábrica <see cref="CriarPassageiro"/> e <see cref="CriarFuncionario"/>
/// (Aula 1, seção 2.3), que criam os dois objetos juntos e já ligados.
/// </remarks>
public class Usuario
{
    /// <summary>Senhas erradas seguidas até bloquear o login (RN-15).</summary>
    public const int MaximoSenhasErradas = 5;

    /// <summary>Tempo de bloqueio depois de 5 senhas ou 5 códigos errados (RN-15).</summary>
    public static readonly TimeSpan TempoBloqueio = TimeSpan.FromMinutes(15);

    public const int TamanhoEmail = 254;

    /// <summary>Usado só pelo EF Core ao ler do banco.</summary>
    private Usuario() { }

    /// <summary>Parte comum das duas fábricas. A conta sempre nasce Pendente.</summary>
    private Usuario(string email, string perfil, DateTime agoraUtc)
    {
        Email = Regras.NormalizarEmail(Validar.Texto(email, TamanhoEmail, nameof(email), "Informe o e-mail."));
        Perfil = perfil;
        Status = StatusConta.Pendente;   // vira Ativo só depois do código do e-mail (RN-14)
        CriadoEm = agoraUtc;
    }

    public int Id { get; private set; }
    public string Email { get; private set; } = "";
    public string? SenhaHash { get; private set; }
    public string Perfil { get; private set; } = "";
    public string Status { get; private set; } = "";
    public int TentativasFalhas { get; private set; }
    public DateTime? BloqueadoAte { get; private set; }
    public DateTime CriadoEm { get; private set; }

    public Passageiro? Passageiro { get; private set; }
    public Funcionario? Funcionario { get; private set; }

    // ------------------------------------------------------------------ Propriedades calculadas
    // Não existem no banco (o AppDbContext manda o EF ignorá-las). O valor é
    // calculado a cada leitura (Aula 1, seção 3, "propriedade calculada").

    /// <summary>Nome mostrado nas telas: o nome social quando houver (RN-20).</summary>
    public string NomeExibicao => Passageiro?.NomeSocial ?? Passageiro?.Nome ?? Funcionario?.Nome ?? Email;

    /// <summary>O cadastro ligado (passageiro ou funcionário) está ativo.</summary>
    public bool CadastroAtivo => Passageiro?.Ativo ?? Funcionario?.Ativo ?? false;

    /// <summary>Pode entrar no sistema: conta confirmada e cadastro ativo.</summary>
    public bool ContaAtiva => Status == StatusConta.Ativo && CadastroAtivo;

    // ------------------------------------------------------------------ Métodos de fábrica

    /// <summary>
    /// Cadastro público do passageiro pelo app (RN-13). O perfil é sempre
    /// Passageiro: nunca vem do cliente (SEG-13).
    /// </summary>
    public static Usuario CriarPassageiro(string email, string nome, string? nomeSocial, string cpf, DateTime agoraUtc)
    {
        var usuario = new Usuario(email, Perfis.Passageiro, agoraUtc);
        usuario.Passageiro = new Passageiro(usuario, nome, nomeSocial, cpf);
        return usuario;
    }

    /// <summary>
    /// Conta de funcionário criada pelo Administrativo ou pelo TI (item 14).
    /// O funcionário recebe um código e cria a própria senha no primeiro acesso.
    /// </summary>
    public static Usuario CriarFuncionario(string email, string perfil, string nome, string cargo, string matricula, DateTime agoraUtc)
    {
        var usuario = new Usuario(email, ValidarPerfilDeFuncionario(perfil), agoraUtc);
        usuario.Funcionario = new Funcionario(usuario, nome, cargo, matricula);
        return usuario;
    }

    /// <summary>
    /// Objeto vazio, nunca salvo. O <c>PasswordHasher</c> pede um usuário como
    /// parâmetro; o login usa este quando o e-mail não existe, para conferir uma
    /// senha falsa e a resposta demorar o mesmo tempo nos dois casos.
    /// </summary>
    public static Usuario SemCadastro() => new();

    // ------------------------------------------------------------------ Senha e bloqueio (RN-15)

    /// <summary>Login bloqueado agora (5 senhas ou 5 códigos errados nos últimos 15 minutos).</summary>
    public bool EstaBloqueado(DateTime agoraUtc) => BloqueadoAte is { } ate && ate > agoraUtc;

    /// <summary>Guarda o hash feito pelo <c>PasswordHasher</c>. A senha em texto nunca chega aqui.</summary>
    public void DefinirSenhaHash(string hash)
        => SenhaHash = Validar.Texto(hash, 256, nameof(hash), "Hash da senha vazio.");

    /// <summary>Conta uma senha errada. Na 5ª seguida, bloqueia por 15 minutos e zera a contagem.</summary>
    public void RegistrarSenhaErrada(DateTime agoraUtc)
    {
        TentativasFalhas++;
        if (TentativasFalhas >= MaximoSenhasErradas)
        {
            BloqueadoAte = agoraUtc + TempoBloqueio;
            TentativasFalhas = 0;
        }
    }

    /// <summary>Bloqueia por 15 minutos depois de 5 códigos errados (RN-15).</summary>
    public void BloquearPorCodigosErrados(DateTime agoraUtc) => BloqueadoAte = agoraUtc + TempoBloqueio;

    /// <summary>Senha certa: a contagem de erros volta a zero.</summary>
    public void ZerarTentativas() => TentativasFalhas = 0;

    // ------------------------------------------------------------------ Status e perfil

    /// <summary>Código do e-mail conferido: a conta Pendente vira Ativo.</summary>
    /// <exception cref="InvalidOperationException">A conta não estava Pendente (bug: quem chama devia ter conferido).</exception>
    public void ConfirmarConta()
    {
        if (Status != StatusConta.Pendente)
            throw new InvalidOperationException("Só uma conta Pendente pode ser confirmada.");

        Status = StatusConta.Ativo;
    }

    /// <summary>
    /// Bloquear ou desbloquear a conta (só o TI, PATCH /usuarios/{id}/status).
    /// Desbloquear também tira o bloqueio de 15 minutos e zera os erros.
    /// </summary>
    /// <returns><c>null</c> quando mudou; senão, o motivo da recusa (mesmo padrão do <see cref="Reserva.Cancelar"/>).</returns>
    public string? AlterarStatusPeloTi(string novoStatus)
    {
        Validar.UmDosValores(novoStatus, [StatusConta.Ativo, StatusConta.Bloqueado], nameof(novoStatus),
            "O status precisa ser Ativo ou Bloqueado.");

        if (Status == StatusConta.Pendente)
            return "A conta ainda não foi confirmada pelo usuário.";

        Status = novoStatus;
        if (novoStatus == StatusConta.Ativo)
        {
            BloqueadoAte = null;
            TentativasFalhas = 0;
        }
        return null;
    }

    /// <summary>Troca o perfil de um funcionário (um dos 6 perfis de funcionário, RN-16).</summary>
    public void AlterarPerfil(string novoPerfil) => Perfil = ValidarPerfilDeFuncionario(novoPerfil);

    private static string ValidarPerfilDeFuncionario(string perfil)
        => Validar.UmDosValores(perfil, Perfis.Funcionarios, nameof(perfil), "Perfil inválido.");
}
