using SkyCrew.Api.Comum;
using SkyCrew.Api.Contratos;
using SkyCrew.Api.Entities;
using SkyCrew.Api.Repositories;

namespace SkyCrew.Api.Services;

// ============================================================================
// Services dos cadastros (aeronaves, destinos, rotas, passageiros,
// funcionários e usuários).
//
// Papel de cada camada (ADR-0001):
//   Endpoint   -> recebe o HTTP e chama o service.
//   Service    -> coordena: busca, chama o método da entidade, salva, responde.
//                 Também confere o que depende de outras linhas do banco
//                 (ex: matrícula repetida) e quem está pedindo (perfil).
//   Entidade   -> guarda as regras do próprio dado (ex: capacidade de 1 a 1000).
//   Repository -> único que fala com o banco.
//   Mapeador   -> converte entidade <-> DTO (Contratos/Mapeadores.cs).
//
// "Não encontrado" lança ErroApi.NaoEncontrado, que o TratamentoErros
// transforma em 404 { "mensagem": "..." }.
// ============================================================================

/// <summary>Cadastro de aeronaves (item 6).</summary>
public sealed class AeronaveService(IAeronaveRepository aeronaves)
{
    public Task<IReadOnlyList<AeronaveDto>> ListarAsync(bool ativo) => aeronaves.ListarAsync(ativo);

    public async Task<AeronaveDto> ObterAsync(int id)
        => await aeronaves.ObterDtoAsync(id) ?? throw NaoEncontrada();

    public async Task<AeronaveDto> CriarAsync(AeronaveRequest dados)
    {
        var aeronave = dados.ParaEntidade();   // o construtor valida
        aeronaves.Adicionar(aeronave);
        await aeronaves.SalvarAsync();         // o banco preenche o Id
        return aeronave.ParaDto();
    }

    public async Task<AeronaveDto> AlterarAsync(int id, AeronaveRequest dados)
    {
        var aeronave = await BuscarParaAlterar(id);
        dados.AplicarEm(aeronave);             // aeronave.AlterarDados(...) valida
        await aeronaves.SalvarAsync();
        return aeronave.ParaDto();
    }

    public async Task AlterarAtivoAsync(int id, bool ativo)
    {
        var aeronave = await BuscarParaAlterar(id);
        aeronave.AlterarAtivo(ativo);
        await aeronaves.SalvarAsync();
    }

    private async Task<Aeronave> BuscarParaAlterar(int id)
        => await aeronaves.ObterParaAlterarAsync(id) ?? throw NaoEncontrada();

    private static ErroApi NaoEncontrada() => ErroApi.NaoEncontrado("Aeronave não encontrada.");
}

/// <summary>Destinos (só leitura; criar e editar é o item 17, "se der tempo").</summary>
public sealed class DestinoService(IDestinoRepository destinos)
{
    public Task<IReadOnlyList<DestinoDto>> ListarAsync(bool ativo) => destinos.ListarAsync(ativo);

    public async Task<DestinoDto> ObterAsync(int id)
        => await destinos.ObterDtoAsync(id) ?? throw ErroApi.NaoEncontrado("Destino não encontrado.");
}

/// <summary>Cadastro de rotas (item 6).</summary>
public sealed class RotaService(IRotaRepository rotas, IDestinoRepository destinos)
{
    public Task<IReadOnlyList<RotaDto>> ListarAsync(bool ativo) => rotas.ListarAsync(ativo);

    public async Task<RotaDto> ObterAsync(int id)
        => await rotas.ObterDtoAsync(id) ?? throw NaoEncontrada();

    public async Task<RotaDto> CriarAsync(RotaRequest dados)
    {
        // O destino vem do banco; a entidade Rota confere se existe e está ativo.
        var destino = await destinos.ObterEntidadeAsync(dados.DestinoId!.Value);
        var rota = dados.ParaEntidade(destino);
        rotas.Adicionar(rota);
        await rotas.SalvarAsync();
        return rota.ParaDto();
    }

    /// <summary>Mudar o preço não muda as reservas antigas (RN-07): o valor fica gravado nelas.</summary>
    public async Task<RotaDto> AlterarAsync(int id, RotaRequest dados)
    {
        var rota = await BuscarParaAlterar(id);
        var destino = await destinos.ObterEntidadeAsync(dados.DestinoId!.Value);
        dados.AplicarEm(rota, destino);
        await rotas.SalvarAsync();
        return rota.ParaDto();
    }

    public async Task AlterarAtivoAsync(int id, bool ativo)
    {
        var rota = await BuscarParaAlterar(id);
        rota.AlterarAtivo(ativo);
        await rotas.SalvarAsync();
    }

    private async Task<Rota> BuscarParaAlterar(int id)
        => await rotas.ObterParaAlterarAsync(id) ?? throw NaoEncontrada();

    private static ErroApi NaoEncontrada() => ErroApi.NaoEncontrado("Rota não encontrada.");
}

/// <summary>Passageiros: o próprio cadastro (app) e a consulta pelo atendimento.</summary>
public sealed class PassageiroService(IPassageiroRepository passageiros)
{
    public async Task<MeuCadastroDto> ObterMeuAsync(int usuarioId)
        => (await BuscarDoUsuario(usuarioId)).ParaMeuCadastroDto();

    /// <summary>Só nome e nome social mudam aqui. CPF não muda; e-mail muda em /auth/email.</summary>
    public async Task<MeuCadastroDto> AlterarMeuAsync(int usuarioId, MeuCadastroRequest dados)
    {
        var passageiro = await BuscarDoUsuario(usuarioId);
        dados.AplicarEm(passageiro);
        await passageiros.SalvarAsync();
        return passageiro.ParaMeuCadastroDto();
    }

    /// <summary>Busca do atendimento. O CPF pode vir com ou sem pontos (ex fictício: "000.000.000-01").</summary>
    public Task<IReadOnlyList<PassageiroDto>> ListarAsync(string? cpf, string? nome, bool ativo)
    {
        string? cpfSoNumeros = null;
        if (!string.IsNullOrWhiteSpace(cpf))
            cpfSoNumeros = Regras.NormalizarCpf(cpf) ?? throw ErroApi.Invalido("CPF inválido.");

        return passageiros.ListarAsync(cpfSoNumeros, nome?.Trim(), ativo);
    }

    public async Task<PassageiroDto> ObterAsync(int id)
        => await passageiros.ObterDtoAsync(id) ?? throw ErroApi.NaoEncontrado("Passageiro não encontrado.");

    private async Task<Passageiro> BuscarDoUsuario(int usuarioId)
        => await passageiros.ObterPorUsuarioIdAsync(usuarioId) ?? throw ErroApi.NaoEncontrado("Passageiro não encontrado.");
}

/// <summary>
/// Cadastro de funcionários (item 14, 7 perfis fixos). Só o Administrador (TI)
/// cria, altera ou desativa uma conta com o perfil Administrador: assim o
/// Administrativo não consegue dar a si mesmo ou a outro o acesso do TI.
/// </summary>
public sealed class FuncionarioService(
    IFuncionarioRepository funcionarios,
    IUsuarioRepository usuarios,
    ISessaoRepository sessoes,
    AuthService auth,
    TimeProvider relogio)   // TimeProvider: o "relógio" é injetado para os testes conseguirem controlar a hora
{
    public Task<IReadOnlyList<FuncionarioDto>> ListarAsync(string? cargo, bool ativo)
        => funcionarios.ListarAsync(cargo?.Trim(), ativo);

    public async Task<FuncionarioDto> ObterAsync(int id)
        => await funcionarios.ObterDtoAsync(id) ?? throw NaoEncontrado();

    /// <summary>A conta nasce Pendente; o funcionário recebe o código e cria a senha em /auth/primeiro-acesso.</summary>
    public async Task<FuncionarioDto> CriarAsync(FuncionarioRequest dados, string perfilDeQuemFaz)
    {
        ConferirPerfilAdministrador(dados.Perfil!, perfilDeQuemFaz);

        // E-mail e matrícula únicos dependem de outras linhas do banco: por isso
        // a conferência fica no service, e não na entidade.
        if (await usuarios.EmailExisteAsync(Regras.NormalizarEmail(dados.Email!)))
            throw ErroApi.Conflito("E-mail já cadastrado.");
        if (await funcionarios.MatriculaExisteAsync(dados.Matricula!.Trim()))
            throw ErroApi.Conflito("Matrícula já cadastrada.");

        var usuario = dados.ParaUsuario(Agora());   // fábrica: usuário Pendente + funcionário ligado
        var funcionario = usuario.Funcionario!;     // a fábrica sempre preenche
        funcionarios.Adicionar(funcionario);
        await funcionarios.SalvarAsync();
        await auth.EnviarPrimeiroAcessoAsync(usuario);
        return funcionario.ParaDto();
    }

    public async Task<FuncionarioDto> AlterarAsync(int id, FuncionarioAlterarRequest dados, string perfilDeQuemFaz, int idDeQuemFaz)
    {
        var funcionario = await BuscarParaAlterar(id);
        ConferirPerfilAdministrador(funcionario.Usuario.Perfil, perfilDeQuemFaz);   // perfil atual
        ConferirPerfilAdministrador(dados.Perfil!, perfilDeQuemFaz);                // perfil novo

        // Ninguém muda o próprio perfil: o único Administrador poderia se rebaixar
        // e o sistema ficaria sem quem administre (achado em 02/11/2026).
        if (funcionario.UsuarioId == idDeQuemFaz && funcionario.Usuario.Perfil != dados.Perfil)
            throw ErroApi.Conflito("Você não pode mudar o perfil da sua própria conta.");

        if (await funcionarios.MatriculaExisteAsync(dados.Matricula!.Trim(), exceto: id))
            throw ErroApi.Conflito("Matrícula já cadastrada.");

        var perfilMudou = funcionario.Usuario.Perfil != dados.Perfil;
        dados.AplicarEm(funcionario);
        await funcionarios.SalvarAsync();

        // O perfil fica dentro do access_token. Para o perfil novo valer já,
        // as sessões abertas são encerradas e a pessoa faz login de novo.
        if (perfilMudou)
            await sessoes.RevogarTodosAsync(funcionario.UsuarioId, Agora());

        return funcionario.ParaDto();
    }

    public async Task AlterarAtivoAsync(int id, bool ativo, string perfilDeQuemFaz, int idDeQuemFaz)
    {
        var funcionario = await BuscarParaAlterar(id);
        ConferirPerfilAdministrador(funcionario.Usuario.Perfil, perfilDeQuemFaz);

        // Igual ao PATCH /usuarios/{id}/status: ninguém desativa a própria conta
        // (sem isso, o único Administrador podia se trancar fora; achado em 02/11/2026).
        if (funcionario.UsuarioId == idDeQuemFaz)
            throw ErroApi.Conflito("Você não pode desativar ou reativar a sua própria conta.");

        funcionario.AlterarAtivo(ativo);
        await funcionarios.SalvarAsync();

        // Desativado: encerra as sessões, para não continuar usando o sistema.
        if (!ativo)
            await sessoes.RevogarTodosAsync(funcionario.UsuarioId, Agora());
    }

    private DateTime Agora() => relogio.GetUtcNow().UtcDateTime;

    private async Task<Funcionario> BuscarParaAlterar(int id)
        => await funcionarios.ObterParaAlterarAsync(id) ?? throw NaoEncontrado();

    private static ErroApi NaoEncontrado() => ErroApi.NaoEncontrado("Funcionário não encontrado.");

    /// <summary>Regra de permissão (depende de quem pede, não do dado), por isso fica no service.</summary>
    private static void ConferirPerfilAdministrador(string perfilEnvolvido, string perfilDeQuemFaz)
    {
        if (perfilEnvolvido == Perfis.Administrador && perfilDeQuemFaz != Perfis.Administrador)
            throw new ErroApi(StatusCodes.Status403Forbidden, "Só o Administrador (TI) pode mexer em contas com o perfil Administrador.");
    }
}

/// <summary>Bloquear e desbloquear contas (só o Administrador - TI).</summary>
public sealed class UsuarioService(IUsuarioRepository usuarios, ISessaoRepository sessoes, TimeProvider relogio)
{
    public async Task AlterarStatusAsync(int id, string status, int idDeQuemFaz)
    {
        if (id == idDeQuemFaz)
            throw ErroApi.Conflito("Você não pode mudar o status da sua própria conta.");

        var usuario = await usuarios.ObterPorIdAsync(id) ?? throw ErroApi.NaoEncontrado("Usuário não encontrado.");

        // A entidade decide se pode; se não pode, devolve o motivo e nada muda.
        if (usuario.AlterarStatusPeloTi(status) is { } motivo)
            throw ErroApi.Conflito(motivo);

        await usuarios.SalvarAsync();

        if (status == StatusConta.Bloqueado)
            await sessoes.RevogarTodosAsync(usuario.Id, relogio.GetUtcNow().UtcDateTime);
    }
}
