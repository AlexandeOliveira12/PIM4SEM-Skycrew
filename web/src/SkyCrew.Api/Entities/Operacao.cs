namespace SkyCrew.Api.Entities;

// ============================================================================
// Entidades da operação: aeronaves, destinos, rotas, voos (docs/07).
//
// Como as entidades deste projeto são escritas (Aula 1 e Aula 2 de PANET):
//
// 1. Propriedades com "private set": só a própria classe muda o valor.
//    Ninguém de fora consegue fazer "aeronave.Capacidade = -5" (encapsulamento,
//    Aula 1, seção 5).
// 2. Construtor público que recebe tudo o que é obrigatório e valida
//    (Aula 1, seção 4). Se o objeto existe, os dados dele são válidos.
// 3. Métodos com nome de ação (ex: AlterarDados, AlterarAtivo) são o único
//    jeito de mudar o estado. A regra fica num lugar só.
// 4. Construtor "private" sem parâmetros: só o EF Core usa, para montar o
//    objeto quando lê uma linha do banco. O código da API não consegue
//    chamá-lo, então não dá para criar uma entidade "vazia" por engano.
// ============================================================================

/// <summary>Tabela Aeronave. Prefixo fictício, ex: "PR-SK01".</summary>
public class Aeronave
{
    public const int TamanhoPrefixo = 10;
    public const int TamanhoModelo = 60;
    public const int CapacidadeMaxima = 1000;

    /// <summary>Usado só pelo EF Core ao ler do banco.</summary>
    private Aeronave() { }

    /// <summary>Cria uma aeronave nova, já ativa.</summary>
    /// <exception cref="DadoInvalidoException">Prefixo, modelo ou capacidade inválidos.</exception>
    public Aeronave(string prefixo, string modelo, int capacidade)
    {
        AlterarDados(prefixo, modelo, capacidade);
        Ativo = true;
    }

    public int Id { get; private set; }
    public string Prefixo { get; private set; } = "";
    public string Modelo { get; private set; } = "";
    public int Capacidade { get; private set; }
    public bool Ativo { get; private set; }

    /// <summary>
    /// Troca os dados da aeronave (PUT /aeronaves/{id}). Usado também pelo
    /// construtor, para as duas operações validarem do mesmo jeito.
    /// </summary>
    public void AlterarDados(string prefixo, string modelo, int capacidade)
    {
        if (capacidade is < 1 or > CapacidadeMaxima)
            throw new DadoInvalidoException($"A capacidade precisa ser de 1 a {CapacidadeMaxima} lugares.", nameof(capacidade));

        // O prefixo é guardado em maiúsculas: "pr-sk01" e "PR-SK01" são a mesma aeronave.
        Prefixo = Validar.Texto(prefixo, TamanhoPrefixo, nameof(prefixo), "Informe o prefixo.").ToUpperInvariant();
        Modelo = Validar.Texto(modelo, TamanhoModelo, nameof(modelo), "Informe o modelo.");
        Capacidade = capacidade;
    }

    /// <summary>Nada é excluído no sistema: o cadastro só é desativado (contrato, "Regras gerais").</summary>
    public void AlterarAtivo(bool ativo) => Ativo = ativo;
}

/// <summary>
/// Tabela Destino: cidade de destino e texto de cultura (RN-19).
/// Só leitura por enquanto: criar e editar destinos é o item 17 ("se der tempo").
/// </summary>
public class Destino
{
    /// <summary>Usado só pelo EF Core ao ler do banco.</summary>
    private Destino() { }

    public int Id { get; private set; }
    public string Cidade { get; private set; } = "";
    public string? TextoCultura { get; private set; }
    public bool Ativo { get; private set; }
}

/// <summary>Tabela Rota: cidade de origem, destino e preço base (RN-07).</summary>
public class Rota
{
    public const int TamanhoCidade = 100;

    /// <summary>Usado só pelo EF Core ao ler do banco.</summary>
    private Rota() { }

    /// <summary>Cria uma rota nova, já ativa.</summary>
    /// <param name="destino">Destino já lido do banco (precisa estar ativo).</param>
    public Rota(string cidadeOrigem, Destino? destino, decimal precoBase)
    {
        AlterarDados(cidadeOrigem, destino, precoBase);
        Ativo = true;
    }

    public int Id { get; private set; }
    public string CidadeOrigem { get; private set; } = "";
    public int DestinoId { get; private set; }
    public decimal PrecoBase { get; private set; }
    public bool Ativo { get; private set; }

    // "null!" avisa o compilador que o EF Core sempre preenche esta propriedade
    // quando ela é lida com Include ou usada numa projeção (Aula 2, seção 3.3).
    public Destino Destino { get; private set; } = null!;

    /// <summary>
    /// Troca os dados da rota. Mudar o preço não muda as reservas antigas
    /// (RN-07): o valor fica gravado em cada reserva.
    /// </summary>
    public void AlterarDados(string cidadeOrigem, Destino? destino, decimal precoBase)
    {
        if (destino is null || !destino.Ativo)
            throw new DadoInvalidoException("Destino não encontrado.", nameof(destino));

        if (precoBase < 0)
            throw new DadoInvalidoException("Preço base inválido.", nameof(precoBase));

        var origem = Validar.Texto(cidadeOrigem, TamanhoCidade, nameof(cidadeOrigem), "Informe a cidade de origem.");

        // "Campinas" e "campinas" são a mesma cidade.
        if (string.Equals(origem, destino.Cidade, StringComparison.OrdinalIgnoreCase))
            throw new DadoInvalidoException("A origem e o destino precisam ser cidades diferentes.", nameof(cidadeOrigem));

        CidadeOrigem = origem;
        Destino = destino;
        DestinoId = destino.Id;
        PrecoBase = precoBase;
    }

    public void AlterarAtivo(bool ativo) => Ativo = ativo;
}

/// <summary>
/// Tabela Voo. Número fictício, ex: "SKY-1001".
/// </summary>
/// <remarks>
/// Não tem construtor público nem métodos de alteração: voos são criados e
/// alterados só pelas procedures usp_CadastrarVoo, usp_AlterarVoo e
/// usp_AtualizarStatusVoo (ADR-0004), porque as regras RN-01 a RN-03 dependem
/// de outras linhas do banco (aeronave livre no horário, por exemplo). Aqui a
/// classe serve só para leitura.
/// </remarks>
public class Voo
{
    /// <summary>Usado só pelo EF Core ao ler do banco.</summary>
    private Voo() { }

    public int Id { get; private set; }
    public string Numero { get; private set; } = "";
    public int RotaId { get; private set; }
    public int AeronaveId { get; private set; }
    public DateTime HorarioPartida { get; private set; }
    public DateTime HorarioChegada { get; private set; }
    public string Status { get; private set; } = "";

    public Rota Rota { get; private set; } = null!;
    public Aeronave Aeronave { get; private set; } = null!;

    // Padrão da Aula 2.5, seção 8.3 ("campo interno de uma entidade"):
    // List<T> privada por dentro, IReadOnlyList<T> por fora. Ninguém de fora
    // faz "voo.Reservas.Add(...)": reserva nova só pela usp_CriarReserva.
    // O EF Core preenche o campo "reservas" direto (configurado no AppDbContext).
    private readonly List<Reserva> reservas = [];

    public IReadOnlyList<Reserva> Reservas => reservas;
}

/// <summary>Tabela Tripulacao (RN-22). Item 18, "se der tempo": por enquanto não é usada.</summary>
public class Tripulacao
{
    /// <summary>Usado só pelo EF Core ao ler do banco.</summary>
    private Tripulacao() { }

    public int Id { get; private set; }
    public int VooId { get; private set; }
    public int FuncionarioId { get; private set; }
    public string Funcao { get; private set; } = "";
    public bool Ativo { get; private set; }
}

/// <summary>Tabela Despesa (RN-17). Item 19, "se der tempo": por enquanto não é usada.</summary>
public class Despesa
{
    /// <summary>Usado só pelo EF Core ao ler do banco.</summary>
    private Despesa() { }

    public int Id { get; private set; }
    public string Descricao { get; private set; } = "";
    public decimal Valor { get; private set; }
    public DateOnly Data { get; private set; }
    public string Categoria { get; private set; } = "";
    public bool Ativo { get; private set; }
}
