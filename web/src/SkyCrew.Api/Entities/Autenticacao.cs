using SkyCrew.Api.Comum;

namespace SkyCrew.Api.Entities;

/// <summary>
/// Tabela RefreshToken: a sessão de 3 dias, trocada a cada uso (ADR-0003).
/// O banco guarda só o SHA-256 do valor do cookie, nunca o valor em si.
/// </summary>
public class RefreshToken
{
    /// <summary>Quanto tempo a sessão dura sem uso (ADR-0003).</summary>
    public static readonly TimeSpan Validade = TimeSpan.FromDays(3);

    /// <summary>Usado só pelo EF Core ao ler do banco.</summary>
    private RefreshToken() { }

    /// <summary>Abre uma sessão nova para o usuário.</summary>
    /// <param name="tokenHash">SHA-256 do valor do cookie (32 bytes).</param>
    public RefreshToken(Usuario usuario, byte[] tokenHash, DateTime agoraUtc)
    {
        if (tokenHash.Length != 32)
            throw new ArgumentException("O hash do refresh token precisa ter 32 bytes (SHA-256).", nameof(tokenHash));

        Usuario = usuario;
        TokenHash = tokenHash;
        CriadoEm = agoraUtc;
        ExpiraEm = agoraUtc + Validade;
    }

    public long Id { get; private set; }
    public int UsuarioId { get; private set; }
    public byte[] TokenHash { get; private set; } = [];
    public DateTime CriadoEm { get; private set; }
    public DateTime ExpiraEm { get; private set; }
    public DateTime? RevogadoEm { get; private set; }
    public long? SubstituidoPorId { get; private set; }

    public Usuario Usuario { get; private set; } = null!;
    public RefreshToken? SubstituidoPor { get; private set; }

    /// <summary>Já foi trocado ou cancelado (logout).</summary>
    public bool EstaRevogado => RevogadoEm is not null;

    /// <summary>Passou dos 3 dias.</summary>
    public bool Venceu(DateTime agoraUtc) => ExpiraEm <= agoraUtc;

    /// <summary>Cancela este token (logout ou sessão vencida). Chamar duas vezes não muda a data da primeira.</summary>
    public void Revogar(DateTime agoraUtc) => RevogadoEm ??= agoraUtc;

    /// <summary>
    /// Rotação (ADR-0003): este token deixa de valer e aponta para o novo. Se
    /// alguém usar este token de novo depois disso, é sinal de roubo.
    /// </summary>
    public void SubstituirPor(RefreshToken novo, DateTime agoraUtc)
    {
        Revogar(agoraUtc);
        SubstituidoPor = novo;
    }
}

/// <summary>Tabela CodigoVerificacao: códigos do segundo fator, mandados por e-mail (ADR-0003).</summary>
public class CodigoVerificacao
{
    public const int MaximoTentativas = 5;   // RN-15
    public const int MaximoReenvios = 3;

    /// <summary>Quanto tempo o código vale (RN-14).</summary>
    public static readonly TimeSpan Validade = TimeSpan.FromMinutes(10);

    /// <summary>Usado só pelo EF Core ao ler do banco.</summary>
    private CodigoVerificacao() { }

    /// <param name="finalidade">Um dos valores de <see cref="Finalidades"/>, ex: "Login".</param>
    /// <param name="codigoHash">HMAC do código de 8 caracteres (o código em texto vai só no e-mail).</param>
    /// <param name="desafioHash">SHA-256 do cookie mfa_pendente. Só existe no login.</param>
    public CodigoVerificacao(Usuario usuario, string finalidade, byte[] codigoHash, byte[]? desafioHash, DateTime agoraUtc)
    {
        Usuario = usuario;
        Finalidade = finalidade;
        CodigoHash = codigoHash;
        DesafioHash = desafioHash;
        CriadoEm = agoraUtc;
        ExpiraEm = agoraUtc + Validade;
    }

    public long Id { get; private set; }
    public int UsuarioId { get; private set; }
    public string Finalidade { get; private set; } = "";
    public byte[] CodigoHash { get; private set; } = [];
    public byte[]? DesafioHash { get; private set; }
    public DateTime CriadoEm { get; private set; }
    public DateTime ExpiraEm { get; private set; }
    public int Tentativas { get; private set; }
    public int Reenvios { get; private set; }
    public DateTime? UsadoEm { get; private set; }

    public Usuario Usuario { get; private set; } = null!;

    /// <summary>Ainda pode ser usado: não usado, não vencido e com menos de 5 erros.</summary>
    public bool Valido(DateTime agoraUtc)
        => UsadoEm is null && ExpiraEm > agoraUtc && Tentativas < MaximoTentativas;

    /// <summary>Ainda pode ser reenviado (até 3 vezes).</summary>
    public bool PodeReenviar => Reenvios < MaximoReenvios;

    /// <summary>Conta um código errado.</summary>
    /// <returns><c>true</c> quando chegou a 5 erros: o código morre e o login deve ser bloqueado (RN-15).</returns>
    public bool RegistrarErro()
    {
        Tentativas++;
        return Tentativas >= MaximoTentativas;
    }

    /// <summary>Código certo: marca como usado (cada código vale uma vez só).</summary>
    public void MarcarUsado(DateTime agoraUtc) => UsadoEm = agoraUtc;

    /// <summary>
    /// Reenvio: troca o código (o anterior deixa de valer), zera os erros e dá
    /// mais 10 minutos.
    /// </summary>
    /// <exception cref="InvalidOperationException">Já foram 3 reenvios (quem chama devia ter conferido <see cref="PodeReenviar"/>).</exception>
    public void Reenviar(byte[] novoCodigoHash, DateTime agoraUtc)
    {
        if (!PodeReenviar)
            throw new InvalidOperationException("Limite de reenvios atingido.");

        CodigoHash = novoCodigoHash;
        Reenvios++;
        Tentativas = 0;
        ExpiraEm = agoraUtc + Validade;
    }
}
