// DADOS FICTÍCIOS: nenhum dado pertence a pessoa ou empresa real
using Microsoft.EntityFrameworkCore;
using SkyCrew.Api.Comum;
using SkyCrew.Api.Contratos;
using SkyCrew.Api.Data;
using SkyCrew.Api.Entities;

namespace SkyCrew.Api.Tests;

/// <summary>
/// Regras que ficam dentro das entidades (Aula 1 de PANET: construtor com
/// validação e encapsulamento). Nenhum destes testes usa banco.
/// </summary>
public class EntidadesTests
{
    private static readonly DateTime Agora = new(2026, 10, 20, 12, 0, 0, DateTimeKind.Utc);

    // ------------------------------------------------------------------ Aeronave

    [Fact]
    public void Aeronave_valida_nasce_ativa_e_com_prefixo_em_maiusculas()
    {
        var aeronave = new Aeronave("  pr-sk01 ", "Modelo Teste 100", 180);

        Assert.Equal("PR-SK01", aeronave.Prefixo);
        Assert.Equal("Modelo Teste 100", aeronave.Modelo);
        Assert.True(aeronave.Ativo);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1001)]
    public void Aeronave_com_capacidade_fora_de_1_a_1000_nao_existe(int capacidade)
    {
        var erro = Assert.Throws<DadoInvalidoException>(() => new Aeronave("PR-SK02", "Modelo Teste", capacidade));

        Assert.Equal("A capacidade precisa ser de 1 a 1000 lugares.", erro.Message);
        Assert.Equal("capacidade", erro.ParamName);   // o nameof no construtor
    }

    [Fact]
    public void Alteracao_invalida_nao_muda_nada_na_aeronave()
    {
        var aeronave = new Aeronave("PR-SK03", "Modelo Teste", 120);

        Assert.Throws<DadoInvalidoException>(() => aeronave.AlterarDados("PR-SK03", "Modelo Teste", -5));

        // A capacidade é conferida antes de qualquer campo mudar.
        Assert.Equal(120, aeronave.Capacidade);
    }

    [Fact]
    public void Mensagem_do_dado_invalido_nao_mostra_o_nome_do_parametro()
    {
        // O ArgumentException comum acrescentaria " (Parameter 'modelo')" no fim.
        var erro = Assert.Throws<DadoInvalidoException>(() => new Aeronave("PR-SK04", "   ", 100));

        Assert.Equal("Informe o modelo.", erro.Message);
    }

    // ------------------------------------------------------------------ Rota

    [Fact]
    public void Rota_sem_destino_valido_nao_existe()
    {
        var erro = Assert.Throws<DadoInvalidoException>(() => new Rota("Cidade Teste A", destino: null, precoBase: 500m));

        Assert.Equal("Destino não encontrado.", erro.Message);
    }

    // ------------------------------------------------------------------ Usuário, passageiro e funcionário

    [Fact]
    public void Cadastro_de_passageiro_cria_usuario_pendente_ligado_ao_passageiro()
    {
        var usuario = Usuario.CriarPassageiro("Ana.Teste@SkyCrew.example", "Ana Teste Souza", "  ", "000.000.000-01", Agora);

        Assert.Equal("ana.teste@skycrew.example", usuario.Email);   // e-mail guardado em minúsculas
        Assert.Equal(Perfis.Passageiro, usuario.Perfil);
        Assert.Equal(StatusConta.Pendente, usuario.Status);
        Assert.False(usuario.ContaAtiva);                         // só depois do código (RN-14)
        Assert.Same(usuario, usuario.Passageiro!.Usuario);         // os dois já ligados
        Assert.Equal("00000000001", usuario.Passageiro.Cpf);       // só números (RN-13)
        Assert.Null(usuario.Passageiro.NomeSocial);                // vazio vira "sem nome social"
    }

    [Fact]
    public void Passageiro_com_cpf_invalido_nao_existe()
    {
        var erro = Assert.Throws<DadoInvalidoException>(
            () => Usuario.CriarPassageiro("bruno.teste@skycrew.example", "Bruno Teste Lima", null, "000.000.000-0A", Agora));

        Assert.Equal("CPF inválido.", erro.Message);
    }

    [Fact]
    public void Funcionario_nao_pode_ter_perfil_de_passageiro()
    {
        Assert.Throws<DadoInvalidoException>(() => Usuario.CriarFuncionario(
            "carla.teste@skycrew.example", Perfis.Passageiro, "Carla Teste Dias", "Atendente", "MAT-0001", Agora));
    }

    [Fact]
    public void Conta_confirmada_e_com_cadastro_ativo_pode_entrar()
    {
        var usuario = Usuario.CriarFuncionario(
            "davi.teste@skycrew.example", Perfis.Atendente, "Davi Teste Melo", "Atendente", "MAT-0002", Agora);

        usuario.ConfirmarConta();
        Assert.True(usuario.ContaAtiva);

        usuario.Funcionario!.AlterarAtivo(false);   // funcionário desativado não entra mais
        Assert.False(usuario.ContaAtiva);
    }

    [Fact]
    public void Cinco_senhas_erradas_bloqueiam_por_15_minutos()   // RN-15
    {
        var usuario = Usuario.CriarPassageiro("eva.teste@skycrew.example", "Eva Teste Rocha", null, "000.000.000-02", Agora);

        for (var i = 0; i < Usuario.MaximoSenhasErradas - 1; i++)
            usuario.RegistrarSenhaErrada(Agora);
        Assert.False(usuario.EstaBloqueado(Agora));

        usuario.RegistrarSenhaErrada(Agora);   // a 5ª
        Assert.True(usuario.EstaBloqueado(Agora.AddMinutes(14)));
        Assert.False(usuario.EstaBloqueado(Agora.AddMinutes(15)));
        Assert.Equal(0, usuario.TentativasFalhas);   // a contagem recomeça depois do bloqueio
    }

    [Fact]
    public void Ti_nao_muda_o_status_de_conta_pendente()
    {
        var usuario = Usuario.CriarPassageiro("fabio.teste@skycrew.example", "Fabio Teste Alves", null, "000.000.000-03", Agora);

        var motivo = usuario.AlterarStatusPeloTi(StatusConta.Bloqueado);

        Assert.Equal("A conta ainda não foi confirmada pelo usuário.", motivo);
        Assert.Equal(StatusConta.Pendente, usuario.Status);   // recusou e nada mudou
    }

    // ------------------------------------------------------------------ Código do segundo fator e sessão

    private static CodigoVerificacao NovoCodigo()
    {
        var usuario = Usuario.CriarPassageiro("gabi.teste@skycrew.example", "Gabi Teste Nunes", null, "000.000.000-04", Agora);
        return new CodigoVerificacao(usuario, Finalidades.Login, new byte[32], desafioHash: null, Agora);
    }

    [Fact]
    public void Codigo_vale_10_minutos()   // RN-14
    {
        var codigo = NovoCodigo();

        Assert.True(codigo.Valido(Agora.AddMinutes(9)));
        Assert.False(codigo.Valido(Agora.AddMinutes(10)));
    }

    [Fact]
    public void Quinto_codigo_errado_avisa_para_bloquear_e_o_codigo_morre()   // RN-15
    {
        var codigo = NovoCodigo();

        for (var i = 0; i < CodigoVerificacao.MaximoTentativas - 1; i++)
            Assert.False(codigo.RegistrarErro());

        Assert.True(codigo.RegistrarErro());
        Assert.False(codigo.Valido(Agora));
    }

    [Fact]
    public void Codigo_pode_ser_reenviado_3_vezes()
    {
        var codigo = NovoCodigo();

        for (var i = 0; i < CodigoVerificacao.MaximoReenvios; i++)
            codigo.Reenviar(new byte[32], Agora);

        Assert.False(codigo.PodeReenviar);
        Assert.Throws<InvalidOperationException>(() => codigo.Reenviar(new byte[32], Agora));
    }

    [Fact]
    public void Rotacao_do_refresh_token_cancela_o_antigo()   // ADR-0003
    {
        var usuario = Usuario.CriarPassageiro("hugo.teste@skycrew.example", "Hugo Teste Prado", null, "000.000.000-05", Agora);
        var antigo = new RefreshToken(usuario, new byte[32], Agora);
        var novo = new RefreshToken(usuario, new byte[32], Agora.AddHours(1));

        antigo.SubstituirPor(novo, Agora.AddHours(1));

        Assert.True(antigo.EstaRevogado);
        Assert.False(novo.EstaRevogado);
        Assert.Same(novo, antigo.SubstituidoPor);
        Assert.True(novo.Venceu(Agora.AddHours(1) + RefreshToken.Validade));
    }
}

/// <summary>
/// Confere o mapeamento do EF Core SEM banco: monta o modelo e traduz as
/// projeções em SQL com ToQueryString, que não executa nada (Aula 4, seção 8).
/// Pega erros como "propriedade sem setter" ou "método que não vira SQL" antes
/// de o banco existir.
/// </summary>
public class MapeamentoEfTests
{
    // Conexão falsa: ninguém conecta, o EF só precisa saber que o banco é SQL Server.
    private static AppDbContext NovoContexto() => new(new DbContextOptionsBuilder<AppDbContext>()
        .UseSqlServer("Server=127.0.0.1,1;Database=SkyCrew;User Id=teste;Password=ficticia;TrustServerCertificate=True")
        .Options);

    [Fact]
    public void Modelo_monta_com_as_entidades_encapsuladas()
    {
        using var db = NovoContexto();

        var voo = db.Model.FindEntityType(typeof(Voo))!;

        // Voo.Reservas é só leitura; o EF precisa achar a List privada "reservas".
        Assert.Equal("reservas", voo.FindNavigation(nameof(Voo.Reservas))!.FieldInfo!.Name);
    }

    [Fact]
    public void Projecoes_viram_sql_com_so_as_colunas_usadas()
    {
        using var db = NovoContexto();

        var sqlVoos = db.Voos.AsNoTracking().Select(VooMapper.ProjecaoResumo).ToQueryString();
        var sqlReservas = db.Reservas.AsNoTracking().Select(ReservaMapper.Projecao).ToQueryString();
        var sqlPassageiros = db.Passageiros.AsNoTracking().Select(PassageiroMapper.Projecao).ToQueryString();
        var sqlRotas = db.Rotas.AsNoTracking().Select(RotaMapper.Projecao).ToQueryString();

        // Lugares livres: o Count das reservas vira COUNT no banco.
        Assert.Contains("COUNT", sqlVoos);
        // Nome social quando houver (RN-20): o "??" vira COALESCE.
        Assert.Contains("COALESCE", sqlReservas);
        // A projeção não traz a coluna SenhaHash do usuário.
        Assert.DoesNotContain("SenhaHash", sqlPassageiros);
        // r.Destino.Cidade vira JOIN, sem Include.
        Assert.Contains("JOIN", sqlRotas);
    }
}
