// DADOS FICTÍCIOS: nenhum dado pertence a pessoa ou empresa real
using Microsoft.Extensions.Options;
using SkyCrew.Api.Comum;
using SkyCrew.Api.Entities;
using SkyCrew.Api.Services;

namespace SkyCrew.Api.Tests;

/// <summary>RN-08 (decidida em 26/10/2026): quem pode cancelar e até quando.</summary>
public class CancelamentoReservaTests
{
    private static readonly DateTime Agora = new(2026, 10, 20, 12, 0, 0, DateTimeKind.Utc);

    /// <summary>
    /// Chama a regra pura da entidade (Reserva.MotivoParaNaoCancelar) com os
    /// valores do cenário. Não precisa de banco nem de montar uma reserva inteira.
    /// </summary>
    private static string? Motivo(double horasAtePartida, string perfil, bool checkin = false,
        string status = StatusReserva.Confirmada, string statusVoo = StatusVoo.Programado)
        => Reserva.MotivoParaNaoCancelar(
            statusReserva: status,
            checkinEm: checkin ? Agora.AddHours(-1) : null,
            partidaUtc: Agora.AddHours(horasAtePartida),
            statusVoo: statusVoo,
            perfilDeQuemPede: perfil,
            agoraUtc: Agora);

    [Fact]
    public void Passageiro_cancela_com_mais_de_24h() =>
        Assert.Null(Motivo(72, Perfis.Passageiro));

    [Fact]
    public void Passageiro_nao_cancela_com_menos_de_24h() =>
        Assert.Contains("24 horas", Motivo(10, Perfis.Passageiro));

    [Fact]
    public void Passageiro_nao_cancela_depois_do_checkin() =>
        Assert.Contains("check-in", Motivo(30, Perfis.Passageiro, checkin: true));

    [Theory]
    [InlineData(Perfis.Atendente)]
    [InlineData(Perfis.Administrador)]
    public void Atendimento_cancela_ate_a_partida_mesmo_com_checkin(string perfil) =>
        Assert.Null(Motivo(2, perfil, checkin: true));

    [Theory]
    [InlineData(Perfis.Passageiro)]
    [InlineData(Perfis.Atendente)]
    [InlineData(Perfis.Administrador)]
    public void Ninguem_cancela_depois_da_partida(string perfil) =>
        Assert.Contains("partiu", Motivo(-1, perfil));

    [Fact]
    public void Voo_concluido_nao_cancela() =>
        Assert.NotNull(Motivo(5, Perfis.Atendente, statusVoo: StatusVoo.Concluido));

    [Fact]
    public void Reserva_ja_cancelada_nao_cancela_de_novo() =>
        Assert.Contains("já está cancelada",
            Motivo(72, Perfis.Atendente, status: StatusReserva.Cancelada));
}

/// <summary>Código do segundo fator (ADR-0003).</summary>
public class CodigoServiceTests
{
    private readonly CodigoService servico =
        new(Options.Create(new MfaOpcoes { ChaveHmac = "chave-ficticia-de-teste-com-32-caracteres!!" }));

    [Fact]
    public void Codigo_tem_8_caracteres_sem_simbolos_que_se_confundem()
    {
        for (var i = 0; i < 500; i++)
        {
            var codigo = CodigoService.NovoCodigo();
            Assert.Equal(8, codigo.Length);
            Assert.All(codigo, c => Assert.Contains(c, CodigoService.Alfabeto));
            Assert.DoesNotContain(codigo, c => "0O1IL".Contains(c));
        }
    }

    [Fact]
    public void Alfabeto_tem_31_simbolos() => Assert.Equal(31, CodigoService.Alfabeto.Distinct().Count());

    [Fact]
    public void Aceita_o_codigo_em_minusculas()
    {
        var hash = servico.HashCodigo("K7XM4QPR");
        Assert.True(servico.Confere(hash, "k7xm4qpr"));
        Assert.False(servico.Confere(hash, "K7XM4QPS"));
    }

    [Fact]
    public void Segredos_sao_diferentes_e_o_hash_tem_32_bytes()
    {
        var a = CodigoService.NovoSegredo();
        var b = CodigoService.NovoSegredo();
        Assert.NotEqual(a, b);
        Assert.Equal(32, CodigoService.HashSegredo(a).Length);
    }
}

/// <summary>Formatos: CPF de teste (RN-13), senha (ADR-0002), fuso e paginação.</summary>
public class FormatosTests
{
    [Theory]
    [InlineData("000.000.000-01", "00000000001")]
    [InlineData("00000000002", "00000000002")]
    [InlineData("000 000 000 03", "00000000003")]
    public void Cpf_de_teste_e_normalizado(string entrada, string esperado) =>
        Assert.Equal(esperado, Regras.NormalizarCpf(entrada));

    [Theory]
    [InlineData("0000000000")]
    [InlineData("000.000.000-0A")]
    [InlineData("")]
    [InlineData(null)]
    public void Cpf_invalido_vira_nulo(string? entrada) => Assert.Null(Regras.NormalizarCpf(entrada));

    [Theory]
    [InlineData(13, false)]
    [InlineData(14, true)]
    [InlineData(64, true)]
    [InlineData(65, false)]
    public void Senha_de_14_a_64_caracteres(int tamanho, bool valida) =>
        Assert.Equal(valida, Regras.SenhaValida(new string('a', tamanho)));

    [Fact]
    public void Dia_de_Brasilia_comeca_as_3h_UTC() =>
        Assert.Equal(new DateTime(2026, 10, 20, 3, 0, 0, DateTimeKind.Utc),
            HorarioBrasilia.InicioDoDiaUtc(new DateOnly(2026, 10, 20)));

    [Fact]
    public void Hoje_em_Brasilia_antes_das_3h_UTC_ainda_e_ontem() =>
        Assert.Equal(new DateOnly(2026, 10, 19),
            HorarioBrasilia.Hoje(new DateTimeOffset(2026, 10, 20, 2, 0, 0, TimeSpan.Zero)));

    [Theory]
    [InlineData(0, 20)]
    [InlineData(1, 101)]
    [InlineData(1, 0)]
    public void Paginacao_fora_do_limite_da_400(int pagina, int tamanho) =>
        Assert.Equal(400, Assert.Throws<ErroApi>(() => Paginacao.De(pagina, tamanho)).Status);

    [Fact]
    public void Paginacao_padrao_e_1_e_20() => Assert.Equal(new Paginacao(1, 20), Paginacao.De(null, null));
}

/// <summary>
/// Achado na bateria de testes do Web (02/11/2026): num computador em
/// português, o limite "99999999.99" do preço base não era entendido e a
/// criação de rota quebrava com 500. A validação tem de funcionar em qualquer idioma.
/// </summary>
public class ValidacaoCulturaTests
{
    private static bool Valido(decimal? preco, string cultura)
    {
        var anterior = System.Globalization.CultureInfo.CurrentCulture;
        System.Globalization.CultureInfo.CurrentCulture = new System.Globalization.CultureInfo(cultura);
        try
        {
            var dados = new SkyCrew.Api.Contratos.RotaRequest { CidadeOrigem = "Cidade Teste", DestinoId = 1, PrecoBase = preco };
            var contexto = new System.ComponentModel.DataAnnotations.ValidationContext(dados);
            return System.ComponentModel.DataAnnotations.Validator.TryValidateObject(dados, contexto, [], validateAllProperties: true);
        }
        finally
        {
            System.Globalization.CultureInfo.CurrentCulture = anterior;
        }
    }

    [Theory]
    [InlineData("pt-BR")]
    [InlineData("en-US")]
    public void Preco_base_valido_passa_em_qualquer_idioma(string cultura) => Assert.True(Valido(310.50m, cultura));

    [Theory]
    [InlineData("pt-BR")]
    [InlineData("en-US")]
    public void Preco_base_negativo_e_recusado_em_qualquer_idioma(string cultura) => Assert.False(Valido(-5m, cultura));
}
