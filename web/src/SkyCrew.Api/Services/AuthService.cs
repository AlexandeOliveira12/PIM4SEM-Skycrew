using Microsoft.AspNetCore.Identity;
using SkyCrew.Api.Comum;
using SkyCrew.Api.Contratos;
using SkyCrew.Api.Entities;
using SkyCrew.Api.Repositories;

namespace SkyCrew.Api.Services;

/// <summary>Valores secretos que viram cookies. Quem grava os cookies é o AuthEndpoints.</summary>
public sealed record Sessao(string AccessToken, DateTimeOffset AccessExpira, string RefreshToken, DateTimeOffset RefreshExpira);

public sealed record LoginConcluido(Sessao Sessao, UsuarioResumo Usuario);

/// <summary>Valor do cookie mfa_pendente (entre a senha e o código).</summary>
public sealed record DesafioMfa(string Valor, DateTimeOffset Expira);

/// <summary>
/// Login com segundo fator, sessão e cadastro (ADR-0002, ADR-0003, RN-13 a RN-15).
/// Mensagens de erro sempre genéricas: nunca dizem se o e-mail existe.
/// </summary>
/// <remarks>
/// Este service coordena o fluxo (buscar, conferir, salvar, mandar e-mail). As
/// regras de cada dado ficam nas entidades: bloqueio por erros no
/// <see cref="Usuario"/>, validade e reenvio no <see cref="CodigoVerificacao"/>,
/// rotação no <see cref="RefreshToken"/>. Os prazos (10 min, 15 min, 3 dias)
/// também estão nelas.
/// </remarks>
public sealed class AuthService(
    IUsuarioRepository usuarios,
    IPassageiroRepository passageiros,
    ISessaoRepository sessoes,
    IPasswordHasher<Usuario> hasher,
    CodigoService codigos,
    TokenService tokens,
    IEmailService email,
    TimeProvider relogio)
{
    private const string CodigoInvalido = "Código inválido ou vencido.";

    // Hash de uma senha qualquer, usado quando o e-mail não existe, para o
    // login demorar o mesmo tempo nos dois casos.
    private static string? hashFicticio;

    private DateTimeOffset Agora => relogio.GetUtcNow();

    // ------------------------------------------------------------------ Login

    /// <summary>1º passo: e-mail e senha. Envia o código e devolve o desafio do cookie mfa_pendente.</summary>
    public async Task<DesafioMfa> LoginAsync(string email, string senha)
    {
        var agora = Agora;
        var usuario = await usuarios.ObterPorEmailAsync(Regras.NormalizarEmail(email));

        if (usuario?.SenhaHash is null || usuario.EstaBloqueado(agora.UtcDateTime))
        {
            // Confere uma senha falsa mesmo assim: a resposta demora o mesmo
            // tempo e não dá para descobrir pelo tempo se o e-mail existe.
            hasher.VerifyHashedPassword(Usuario.SemCadastro(), HashFicticio(), senha);
            throw ErroApi.NaoAutorizado();
        }

        var resultado = hasher.VerifyHashedPassword(usuario, usuario.SenhaHash, senha);
        if (resultado == PasswordVerificationResult.Failed)
        {
            usuario.RegistrarSenhaErrada(agora.UtcDateTime);   // na 5ª, bloqueia 15 min (RN-15)
            await usuarios.SalvarAsync();
            throw ErroApi.NaoAutorizado();
        }

        if (!usuario.ContaAtiva)
            throw ErroApi.NaoAutorizado();

        // O PasswordHasher avisa quando o hash foi feito com menos repetições
        // que o padrão atual: aproveita a senha certa para refazer (ADR-0002).
        if (resultado == PasswordVerificationResult.SuccessRehashNeeded)
            usuario.DefinirSenhaHash(hasher.HashPassword(usuario, senha));
        usuario.ZerarTentativas();

        var desafio = CodigoService.NovoSegredo();
        await CriarCodigoAsync(usuario, Finalidades.Login, CodigoService.HashSegredo(desafio));
        return new DesafioMfa(desafio, agora + CodigoVerificacao.Validade);
    }

    /// <summary>2º passo: o código do e-mail. Abre a sessão.</summary>
    public async Task<LoginConcluido> ConfirmarMfaAsync(string? desafio, string codigo)
    {
        if (string.IsNullOrEmpty(desafio))
            throw ErroApi.NaoAutorizado(CodigoInvalido);

        var registro = await sessoes.ObterCodigoPorDesafioAsync(CodigoService.HashSegredo(desafio));
        if (registro is null || registro.Finalidade != Finalidades.Login)
            throw ErroApi.NaoAutorizado(CodigoInvalido);

        var usuario = registro.Usuario;
        await ValidarCodigoAsync(registro, usuario, codigo);

        if (!usuario.ContaAtiva)
            throw ErroApi.NaoAutorizado(CodigoInvalido);

        return await IniciarSessaoAsync(usuario);
    }

    /// <summary>
    /// Reenvia o código: no login (pelo cookie mfa_pendente) ou na conta
    /// pendente (pelo e-mail). Até 3 reenvios por código. E-mail que não existe
    /// não dá erro (não revela nada). Devolve o desafio quando foi pelo login,
    /// para o cookie ser renovado.
    /// </summary>
    public async Task<DesafioMfa?> ReenviarCodigoAsync(string? desafio, string? emailInformado)
    {
        var agora = Agora;
        CodigoVerificacao? registro = null;
        Usuario? usuario = null;
        string? finalidade = null;

        if (!string.IsNullOrEmpty(desafio))
        {
            registro = await sessoes.ObterCodigoPorDesafioAsync(CodigoService.HashSegredo(desafio));
            if (registro?.Finalidade == Finalidades.Login && registro.UsadoEm is null)
            {
                usuario = registro.Usuario;
                finalidade = Finalidades.Login;
            }
            else registro = null;
        }
        else if (!string.IsNullOrWhiteSpace(emailInformado))
        {
            usuario = await usuarios.ObterPorEmailAsync(Regras.NormalizarEmail(emailInformado));
            if (usuario?.Status == StatusConta.Pendente)
            {
                finalidade = usuario.Passageiro is not null ? Finalidades.Cadastro : Finalidades.PrimeiroAcesso;
                registro = await sessoes.ObterUltimoCodigoAsync(usuario.Id, finalidade);
            }
            else usuario = null;
        }
        else
        {
            throw ErroApi.Invalido("Informe o e-mail.");
        }

        if (usuario is null || finalidade is null)
            return null;

        if (usuario.EstaBloqueado(agora.UtcDateTime))
            throw ErroApi.MuitasTentativas();

        // Conta pendente sem código aberto (ex: o código nunca chegou): cria um novo.
        if (registro is null)
        {
            await CriarCodigoAsync(usuario, finalidade, null);
            return null;
        }

        if (!registro.PodeReenviar)
            throw ErroApi.MuitasTentativas();

        var codigo = CodigoService.NovoCodigo();
        registro.Reenviar(codigos.HashCodigo(codigo), agora.UtcDateTime);   // o código anterior deixa de valer
        await sessoes.SalvarAsync();
        await email.EnviarCodigoAsync(usuario.Email, codigo, finalidade);

        return finalidade == Finalidades.Login ? new DesafioMfa(desafio!, agora + CodigoVerificacao.Validade) : null;
    }

    // ------------------------------------------------------------------ Sessão

    /// <summary>
    /// Troca o refresh token por um novo (rotação). Token já trocado ou
    /// cancelado usado de novo = sinal de roubo: cancela todos do usuário.
    /// </summary>
    public async Task<Sessao> RenovarAsync(string? refreshToken)
    {
        if (string.IsNullOrEmpty(refreshToken))
            throw ErroApi.NaoAutorizado("Sessão encerrada. Faça login de novo.");

        var agora = Agora;
        var token = await sessoes.ObterTokenPorHashAsync(CodigoService.HashSegredo(refreshToken))
            ?? throw ErroApi.NaoAutorizado("Sessão encerrada. Faça login de novo.");

        if (token.EstaRevogado)
        {
            await sessoes.RevogarTodosAsync(token.UsuarioId, agora.UtcDateTime);
            throw ErroApi.NaoAutorizado("Sessão encerrada. Faça login de novo.");
        }

        var usuario = token.Usuario;
        if (token.Venceu(agora.UtcDateTime) || !usuario.ContaAtiva || usuario.EstaBloqueado(agora.UtcDateTime))
        {
            token.Revogar(agora.UtcDateTime);
            await sessoes.SalvarAsync();
            throw ErroApi.NaoAutorizado("Sessão encerrada. Faça login de novo.");
        }

        var (novoValor, novoRegistro) = NovoRefreshToken(usuario, agora);
        token.SubstituirPor(novoRegistro, agora.UtcDateTime);   // rotação: o antigo deixa de valer

        var (accessToken, accessExpira) = tokens.CriarAccessToken(usuario.Id, usuario.Perfil, agora);
        await sessoes.SalvarAsync();
        return new Sessao(accessToken, accessExpira, novoValor, agora + RefreshToken.Validade);
    }

    /// <summary>Logout: cancela o refresh token no banco (ADR-0003).</summary>
    public async Task SairAsync(string? refreshToken)
    {
        if (string.IsNullOrEmpty(refreshToken)) return;
        var token = await sessoes.ObterTokenPorHashAsync(CodigoService.HashSegredo(refreshToken));
        if (token is null || token.EstaRevogado) return;
        token.Revogar(Agora.UtcDateTime);
        await sessoes.SalvarAsync();
    }

    // ------------------------------------------------------------------ Cadastro e primeiro acesso

    /// <summary>
    /// Cadastro público de passageiro (RN-13, RN-14). A resposta é sempre a
    /// mesma, exista ou não o e-mail ou o CPF. A conta fica Pendente até o código.
    /// </summary>
    public async Task CadastrarAsync(CadastroRequest dados)
    {
        var cpf = Regras.NormalizarCpf(dados.Cpf) ?? throw ErroApi.Invalido("CPF inválido.");
        var emailNovo = Regras.NormalizarEmail(dados.Email!);

        var existente = await usuarios.ObterPorEmailAsync(emailNovo);
        if (existente is not null)
        {
            // A própria pessoa tentando de novo antes de confirmar: manda outro código.
            if (existente.Status == StatusConta.Pendente && existente.Passageiro is not null && !existente.EstaBloqueado(Agora.UtcDateTime))
                await CriarCodigoAsync(existente, Finalidades.Cadastro, null);
            return;
        }

        if (await passageiros.CpfExisteAsync(cpf))
            return;

        // Fábrica (Contratos/Mapeadores.cs -> Usuario.CriarPassageiro): usuário
        // Pendente, perfil Passageiro fixo (nunca vem do cliente, SEG-13) e o
        // passageiro já ligado. Os construtores validam nome e CPF.
        var usuario = dados.ParaUsuario(Agora.UtcDateTime);
        usuario.DefinirSenhaHash(hasher.HashPassword(usuario, dados.Senha!));
        usuarios.Adicionar(usuario);

        try
        {
            await usuarios.SalvarAsync("repetido");
        }
        catch (ErroApi erro) when (erro.Status == StatusCodes.Status409Conflict)
        {
            return; // outro cadastro com o mesmo e-mail ou CPF chegou antes
        }

        await CriarCodigoAsync(usuario, Finalidades.Cadastro, null);
    }

    /// <summary>Confirma a conta do passageiro com o código e já abre a sessão.</summary>
    public async Task<LoginConcluido> ConfirmarCadastroAsync(string emailInformado, string codigo)
    {
        var usuario = await usuarios.ObterPorEmailAsync(Regras.NormalizarEmail(emailInformado));
        if (usuario is null || usuario.Status != StatusConta.Pendente || usuario.Passageiro is null)
            throw ErroApi.NaoAutorizado(CodigoInvalido);

        var registro = await sessoes.ObterUltimoCodigoAsync(usuario.Id, Finalidades.Cadastro)
            ?? throw ErroApi.NaoAutorizado(CodigoInvalido);

        await ValidarCodigoAsync(registro, usuario, codigo);
        usuario.ConfirmarConta();   // Pendente -> Ativo
        return await IniciarSessaoAsync(usuario);
    }

    /// <summary>Primeiro acesso do funcionário: código do e-mail + senha nova.</summary>
    public async Task<LoginConcluido> PrimeiroAcessoAsync(string emailInformado, string codigo, string senha)
    {
        if (!Regras.SenhaValida(senha))
            throw ErroApi.Invalido(Regras.MensagemSenha);

        var usuario = await usuarios.ObterPorEmailAsync(Regras.NormalizarEmail(emailInformado));
        if (usuario is null || usuario.Status != StatusConta.Pendente || usuario.Funcionario is null)
            throw ErroApi.NaoAutorizado(CodigoInvalido);

        var registro = await sessoes.ObterUltimoCodigoAsync(usuario.Id, Finalidades.PrimeiroAcesso)
            ?? throw ErroApi.NaoAutorizado(CodigoInvalido);

        await ValidarCodigoAsync(registro, usuario, codigo);
        usuario.DefinirSenhaHash(hasher.HashPassword(usuario, senha));
        usuario.ConfirmarConta();
        return await IniciarSessaoAsync(usuario);
    }

    /// <summary>Usado pelo cadastro de funcionário: manda o código do primeiro acesso.</summary>
    public Task EnviarPrimeiroAcessoAsync(Usuario usuario) => CriarCodigoAsync(usuario, Finalidades.PrimeiroAcesso, null);

    // ------------------------------------------------------------------ Apoio

    /// <summary>Cria o código (o anterior da mesma finalidade deixa de valer), salva e envia por e-mail.</summary>
    private async Task CriarCodigoAsync(Usuario usuario, string finalidade, byte[]? desafioHash)
    {
        var agora = Agora.UtcDateTime;
        if (usuario.Id != 0)
            await sessoes.InvalidarCodigosAsync(usuario.Id, finalidade, agora);

        // O banco guarda só o hash; o código em texto vai apenas no e-mail.
        var codigo = CodigoService.NovoCodigo();
        sessoes.AdicionarCodigo(new CodigoVerificacao(usuario, finalidade, codigos.HashCodigo(codigo), desafioHash, agora));
        await sessoes.SalvarAsync();
        await email.EnviarCodigoAsync(usuario.Email, codigo, finalidade);
    }

    /// <summary>Confere o código. 5 erros cancelam o código e bloqueiam o login por 15 min (RN-15).</summary>
    private async Task ValidarCodigoAsync(CodigoVerificacao registro, Usuario usuario, string codigo)
    {
        var agora = Agora.UtcDateTime;
        if (usuario.EstaBloqueado(agora) || !registro.Valido(agora))
            throw ErroApi.NaoAutorizado(CodigoInvalido);

        if (!codigos.Confere(registro.CodigoHash, codigo))
        {
            // RegistrarErro devolve true no 5º erro: o código morre e o login fica bloqueado.
            if (registro.RegistrarErro())
                usuario.BloquearPorCodigosErrados(agora);
            await sessoes.SalvarAsync();
            throw ErroApi.NaoAutorizado(CodigoInvalido);
        }

        registro.MarcarUsado(agora);   // uso único
    }

    private async Task<LoginConcluido> IniciarSessaoAsync(Usuario usuario)
    {
        var agora = Agora;
        var (refreshValor, _) = NovoRefreshToken(usuario, agora);
        usuario.ZerarTentativas();
        await sessoes.SalvarAsync();   // salva também o usuário e o código usado (mesmo DbContext)

        var (accessToken, accessExpira) = tokens.CriarAccessToken(usuario.Id, usuario.Perfil, agora);
        return new LoginConcluido(
            new Sessao(accessToken, accessExpira, refreshValor, agora + RefreshToken.Validade),
            new UsuarioResumo(usuario.Id, usuario.NomeExibicao, usuario.Perfil));
    }

    private (string Valor, RefreshToken Registro) NovoRefreshToken(Usuario usuario, DateTimeOffset agora)
    {
        // "valor" vai para o cookie; o banco guarda só o SHA-256 dele.
        var valor = CodigoService.NovoSegredo();
        var registro = new RefreshToken(usuario, CodigoService.HashSegredo(valor), agora.UtcDateTime);
        sessoes.AdicionarToken(registro);
        return (valor, registro);
    }

    private string HashFicticio()
        => hashFicticio ??= hasher.HashPassword(Usuario.SemCadastro(), "senha-ficticia-so-para-igualar-o-tempo");
}
