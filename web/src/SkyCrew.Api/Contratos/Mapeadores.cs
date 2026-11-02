using System.Linq.Expressions;
using SkyCrew.Api.Comum;
using SkyCrew.Api.Entities;

namespace SkyCrew.Api.Contratos;

// ============================================================================
// Mapeadores: a conversão entre entidade e DTO fica toda aqui, num lugar só
// (Aula 2 de PANET, seção 6 "DTO e mapeamento").
//
// Cada mapeador é uma classe estática com métodos de extensão:
//   - ParaDto(this Entidade)        entidade -> DTO de saída (o JSON da resposta)
//   - ParaEntidade(this XxxRequest) DTO de entrada -> entidade nova, passando
//                                   pelo construtor, que valida (Aula 2, seção 6.3)
//   - AplicarEm(this XxxRequest, e) DTO de entrada -> alteração de uma entidade
//                                   que já existe, pelos métodos dela
//
// Projeção (Aula 4, seção 3): nas consultas ao banco, o Select precisa de uma
// "árvore de expressão" (Expression), que o EF Core traduz em SQL e traz só as
// colunas usadas. Um método comum (como ParaDto) não pode ser traduzido
// (Aula 4, seção 1.2). Por isso cada mapeador tem:
//   - Projecao: a Expression, usada pelos repositórios no Select;
//   - ParaDto:  a mesma Expression compilada uma vez (Compile), para converter
//               objetos que já estão na memória.
// Assim a regra de conversão é escrita uma vez só e serve aos dois casos.
//
// Sobre o "!" nos DTOs de entrada: as propriedades dos *Request são anuláveis
// (string?, int?) para o [Required] conseguir perceber o campo que não veio.
// Quando o código chega aqui, o FiltroValidacao (Comum/Validacao.cs) já
// conferiu os [Required] e respondeu 400 se faltava algo. O "!" (Aula 2,
// seção 3.3) só registra essa garantia para o compilador. Ele fica concentrado
// neste arquivo, em vez de espalhado pelos services.
// ============================================================================

/// <summary>Aeronave &lt;-&gt; AeronaveDto / AeronaveRequest.</summary>
public static class AeronaveMapper
{
    public static readonly Expression<Func<Aeronave, AeronaveDto>> Projecao =
        a => new AeronaveDto(a.Id, a.Prefixo, a.Modelo, a.Capacidade, a.Ativo);

    // Compile() transforma a Expression em código executável. É caro, então é
    // feito uma vez só (campo static readonly), como na "reflexão controlada"
    // da Aula 2, seção 3.4.
    private static readonly Func<Aeronave, AeronaveDto> converter = Projecao.Compile();

    public static AeronaveDto ParaDto(this Aeronave aeronave) => converter(aeronave);

    /// <summary>POST /aeronaves: o construtor da entidade valida (Aula 2, seção 6.3).</summary>
    public static Aeronave ParaEntidade(this AeronaveRequest dados)
        => new(dados.Prefixo!, dados.Modelo!, dados.Capacidade!.Value);

    /// <summary>PUT /aeronaves/{id}.</summary>
    public static void AplicarEm(this AeronaveRequest dados, Aeronave aeronave)
        => aeronave.AlterarDados(dados.Prefixo!, dados.Modelo!, dados.Capacidade!.Value);
}

/// <summary>Destino -&gt; DestinoDto (destinos são só leitura por enquanto).</summary>
public static class DestinoMapper
{
    public static readonly Expression<Func<Destino, DestinoDto>> Projecao =
        d => new DestinoDto(d.Id, d.Cidade, d.TextoCultura, d.Ativo);

    private static readonly Func<Destino, DestinoDto> converter = Projecao.Compile();

    public static DestinoDto ParaDto(this Destino destino) => converter(destino);
}

/// <summary>Rota &lt;-&gt; RotaDto / RotaRequest.</summary>
public static class RotaMapper
{
    // r.Destino.Cidade: no banco vira um JOIN com a tabela Destino (Aula 4, seção 2.3).
    public static readonly Expression<Func<Rota, RotaDto>> Projecao =
        r => new RotaDto(r.Id, r.CidadeOrigem, r.DestinoId, r.Destino.Cidade, r.PrecoBase, r.Ativo);

    private static readonly Func<Rota, RotaDto> converter = Projecao.Compile();

    /// <summary>Precisa do <see cref="Rota.Destino"/> carregado (o construtor e o AlterarDados já ligam).</summary>
    public static RotaDto ParaDto(this Rota rota) => converter(rota);

    /// <param name="destino">Destino lido do banco pelo DestinoId enviado (null se não existe).</param>
    public static Rota ParaEntidade(this RotaRequest dados, Destino? destino)
        => new(dados.CidadeOrigem!, destino, dados.PrecoBase!.Value);

    public static void AplicarEm(this RotaRequest dados, Rota rota, Destino? destino)
        => rota.AlterarDados(dados.CidadeOrigem!, destino, dados.PrecoBase!.Value);
}

/// <summary>Voo -&gt; VooResumoDto / VooDetalheDto, e VooRequest -&gt; DadosVoo.</summary>
public static class VooMapper
{
    /// <summary>
    /// Item da lista GET /voos. Os lugares livres são calculados no banco: o
    /// Count dentro do Select vira uma subconsulta COUNT no SQL, sem trazer as reservas.
    /// </summary>
    public static readonly Expression<Func<Voo, VooResumoDto>> ProjecaoResumo = v => new VooResumoDto(
        v.Id, v.Numero, v.Rota.CidadeOrigem, v.Rota.Destino.Cidade,
        v.HorarioPartida, v.HorarioChegada, v.Status,
        v.Aeronave.Capacidade - v.Reservas.Count(r => r.Status == StatusReserva.Confirmada));

    /// <summary>GET /voos/{id}: voo com rota, aeronave, lugares livres e cultura do destino (RN-19).</summary>
    public static readonly Expression<Func<Voo, VooDetalheDto>> ProjecaoDetalhe = v => new VooDetalheDto(
        v.Id, v.Numero,
        new RotaDto(v.Rota.Id, v.Rota.CidadeOrigem, v.Rota.DestinoId, v.Rota.Destino.Cidade, v.Rota.PrecoBase, v.Rota.Ativo),
        new AeronaveDoVooDto(v.Aeronave.Id, v.Aeronave.Prefixo, v.Aeronave.Modelo, v.Aeronave.Capacidade),
        v.HorarioPartida, v.HorarioChegada, v.Status,
        v.Aeronave.Capacidade - v.Reservas.Count(r => r.Status == StatusReserva.Confirmada),
        v.Rota.Destino.TextoCultura);

    /// <summary>
    /// POST e PUT /voos. O voo é gravado por procedure (ADR-0004), então não há
    /// entidade para criar: o DTO de entrada vira um <see cref="DadosVoo"/>,
    /// com os valores já limpos e sem nada anulável.
    /// </summary>
    public static DadosVoo ParaDados(this VooRequest dados) => new(
        Numero: dados.Numero!.Trim().ToUpperInvariant(),   // "sky-1001" e "SKY-1001" são o mesmo voo
        RotaId: dados.RotaId!.Value,
        AeronaveId: dados.AeronaveId!.Value,
        Partida: dados.Partida!.Value,
        Chegada: dados.Chegada!.Value);
}

/// <summary>Reserva -&gt; ReservaDto.</summary>
public static class ReservaMapper
{
    /// <summary>
    /// Traz junto o número e a rota do voo e o nome do passageiro (o nome
    /// social quando houver, RN-20), para as telas não precisarem de outra chamada.
    /// </summary>
    public static readonly Expression<Func<Reserva, ReservaDto>> Projecao = r => new ReservaDto(
        r.Id, r.VooId, r.Voo.Numero, r.Voo.Rota.CidadeOrigem, r.Voo.Rota.Destino.Cidade, r.Voo.HorarioPartida,
        r.PassageiroId, r.Passageiro.NomeSocial ?? r.Passageiro.Nome, r.Valor, r.FormaPagamento,
        r.Status, r.CriadaEm, r.CanceladaEm, r.CheckinEm);
}

/// <summary>Passageiro -&gt; PassageiroDto / MeuCadastroDto, e CadastroRequest -&gt; Usuario.</summary>
public static class PassageiroMapper
{
    public static readonly Expression<Func<Passageiro, PassageiroDto>> Projecao =
        p => new PassageiroDto(p.Id, p.Nome, p.NomeSocial, p.Cpf, p.Usuario.Email, p.Ativo, p.UsuarioId, p.Usuario.Status);

    private static readonly Func<Passageiro, PassageiroDto> converter = Projecao.Compile();

    public static PassageiroDto ParaDto(this Passageiro passageiro) => converter(passageiro);

    /// <summary>GET e PUT /passageiros/me. Precisa do <see cref="Passageiro.Usuario"/> carregado.</summary>
    public static MeuCadastroDto ParaMeuCadastroDto(this Passageiro p)
        => new(p.Id, p.Nome, p.NomeSocial, p.Cpf, p.Usuario.Email);

    /// <summary>PUT /passageiros/me.</summary>
    public static void AplicarEm(this MeuCadastroRequest dados, Passageiro passageiro)
        => passageiro.AlterarNomes(dados.Nome!, dados.NomeSocial);

    /// <summary>
    /// POST /auth/cadastro: cria o usuário Pendente com o passageiro ligado
    /// (método de fábrica <see cref="Usuario.CriarPassageiro"/>).
    /// </summary>
    public static Usuario ParaUsuario(this CadastroRequest dados, DateTime agoraUtc)
        => Usuario.CriarPassageiro(dados.Email!, dados.Nome!, dados.NomeSocial, dados.Cpf!, agoraUtc);
}

/// <summary>Funcionario -&gt; FuncionarioDto, e FuncionarioRequest -&gt; Usuario.</summary>
public static class FuncionarioMapper
{
    public static readonly Expression<Func<Funcionario, FuncionarioDto>> Projecao =
        f => new FuncionarioDto(f.Id, f.Nome, f.Cargo, f.Matricula, f.Usuario.Email, f.Usuario.Perfil, f.Ativo, f.UsuarioId, f.Usuario.Status);

    private static readonly Func<Funcionario, FuncionarioDto> converter = Projecao.Compile();

    /// <summary>Precisa do <see cref="Funcionario.Usuario"/> carregado.</summary>
    public static FuncionarioDto ParaDto(this Funcionario funcionario) => converter(funcionario);

    /// <summary>POST /funcionarios: cria o usuário Pendente com o funcionário ligado.</summary>
    public static Usuario ParaUsuario(this FuncionarioRequest dados, DateTime agoraUtc)
        => Usuario.CriarFuncionario(dados.Email!, dados.Perfil!, dados.Nome!, dados.Cargo!, dados.Matricula!, agoraUtc);

    /// <summary>PUT /funcionarios/{id}: dados do funcionário e perfil do usuário dele.</summary>
    public static void AplicarEm(this FuncionarioAlterarRequest dados, Funcionario funcionario)
    {
        funcionario.AlterarDados(dados.Nome!, dados.Cargo!, dados.Matricula!);
        funcionario.Usuario.AlterarPerfil(dados.Perfil!);
    }
}
