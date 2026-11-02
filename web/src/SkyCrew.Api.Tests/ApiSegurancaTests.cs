// DADOS FICTÍCIOS: nenhum dado pertence a pessoa ou empresa real
using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Options;
using SkyCrew.Api.Comum;
using SkyCrew.Api.Entities;
using SkyCrew.Api.Services;

namespace SkyCrew.Api.Tests;

/// <summary>
/// Sobe a API de verdade em memória e confere as verificações de segurança
/// que não precisam do banco (docs/10-seguranca.md). As chaves são fictícias.
/// </summary>
public class ApiSegurancaTests : IClassFixture<ApiSegurancaTests.Api>
{
    private const string ChaveJwt = "chave-jwt-ficticia-so-para-os-testes-0123456789";

    public sealed class Api : WebApplicationFactory<Program>
    {
        public Api()
        {
            // Variáveis de ambiente: lidas pelo Program antes do Build.
            Environment.SetEnvironmentVariable("Jwt__Chave", ChaveJwt);
            Environment.SetEnvironmentVariable("Mfa__ChaveHmac", "chave-hmac-ficticia-so-para-os-testes-012345");
            Environment.SetEnvironmentVariable("ConnectionStrings__SkyCrew",
                "Server=127.0.0.1,1;Database=SkyCrew;User Id=teste;Password=ficticia;Connect Timeout=1;TrustServerCertificate=True");
        }
    }

    private readonly Api api;
    public ApiSegurancaTests(Api api) => this.api = api;

    private HttpClient Cliente() => api.CreateClient(new WebApplicationFactoryClientOptions
    {
        BaseAddress = new Uri("https://localhost"),
        HandleCookies = false,
        AllowAutoRedirect = false
    });

    private static string Token(string perfil, int id = 7)
    {
        var servico = new TokenService(Options.Create(new JwtOpcoes { Chave = ChaveJwt }));
        return servico.CriarAccessToken(id, perfil, DateTimeOffset.UtcNow).Token;
    }

    private static HttpRequestMessage Pedido(HttpMethod metodo, string rota, string? token = null, object? corpo = null)
    {
        var pedido = new HttpRequestMessage(metodo, rota);
        if (token is not null) pedido.Headers.Add("Cookie", $"access_token={token}");
        if (corpo is not null) pedido.Content = JsonContent.Create(corpo);
        return pedido;
    }

    private static async Task<string> MensagemDe(HttpResponseMessage resposta)
        => (await resposta.Content.ReadFromJsonAsync<Mensagem>())!.mensagem;

    [Fact]
    public async Task Health_responde_ok_sem_login()
    {
        var resposta = await Cliente().GetAsync("/health");
        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        Assert.Contains("ok", await resposta.Content.ReadAsStringAsync());
    }

    [Fact] // bateria de 02/11/2026: cabeçalhos contra clickjacking e "adivinhação" de tipo
    public async Task Respostas_trazem_cabecalhos_de_seguranca()
    {
        var resposta = await Cliente().GetAsync("/health");
        Assert.Equal("nosniff", resposta.Headers.GetValues("X-Content-Type-Options").Single());
        Assert.Equal("DENY", resposta.Headers.GetValues("X-Frame-Options").Single());
        Assert.Contains("frame-ancestors 'none'", resposta.Headers.GetValues("Content-Security-Policy").Single());
    }

    [Theory] // SEG-03
    [InlineData("/api/v1/reservas")]
    [InlineData("/api/v1/voos")]
    [InlineData("/api/v1/passageiros/me")]
    [InlineData("/api/v1/dashboard")]
    public async Task Rota_sem_login_da_401_com_mensagem(string rota)
    {
        var resposta = await Cliente().GetAsync(rota);
        Assert.Equal(HttpStatusCode.Unauthorized, resposta.StatusCode);
        Assert.Equal("Faça login para continuar.", await MensagemDe(resposta));
    }

    [Fact] // SEG-02 / ADR-0002: o token só vale no cookie, nunca no header
    public async Task Token_no_header_Authorization_nao_vale()
    {
        var pedido = new HttpRequestMessage(HttpMethod.Get, "/api/v1/passageiros");
        pedido.Headers.Authorization = new("Bearer", Token(Perfis.Atendente));
        var resposta = await Cliente().SendAsync(pedido);
        Assert.Equal(HttpStatusCode.Unauthorized, resposta.StatusCode);
    }

    [Fact]
    public async Task Token_com_assinatura_falsa_da_401()
    {
        var token = Token(Perfis.Administrador);
        var falso = token[..^4] + (token[^4..] == "AAAA" ? "BBBB" : "AAAA");
        var resposta = await Cliente().SendAsync(Pedido(HttpMethod.Get, "/api/v1/funcionarios", falso));
        Assert.Equal(HttpStatusCode.Unauthorized, resposta.StatusCode);
    }

    [Theory] // SEG-04
    [InlineData("/api/v1/passageiros")]
    [InlineData("/api/v1/funcionarios")]
    [InlineData("/api/v1/reservas")]
    [InlineData("/api/v1/dashboard")]
    [InlineData("/api/v1/aeronaves")]
    public async Task Passageiro_em_rota_de_funcionario_da_403(string rota)
    {
        var resposta = await Cliente().SendAsync(Pedido(HttpMethod.Get, rota, Token(Perfis.Passageiro)));
        Assert.Equal(HttpStatusCode.Forbidden, resposta.StatusCode);
        Assert.Equal("Você não tem permissão para esta ação.", await MensagemDe(resposta));
    }

    [Fact] // RN-16: Atendente não cadastra aeronave
    public async Task Atendente_nao_cria_aeronave()
    {
        var resposta = await Cliente().SendAsync(Pedido(HttpMethod.Post, "/api/v1/aeronaves", Token(Perfis.Atendente),
            new { prefixo = "PR-SK99", modelo = "Modelo Teste 9", capacidade = 10 }));
        Assert.Equal(HttpStatusCode.Forbidden, resposta.StatusCode);
    }

    [Fact] // SEG-14 + ADR-0002: senha com 13 caracteres
    public async Task Cadastro_com_senha_curta_da_400()
    {
        var resposta = await Cliente().PostAsJsonAsync("/api/v1/auth/cadastro", new
        {
            nome = "Ana Teste Souza", cpf = "000.000.000-01", email = "ana.teste@skycrew.example", senha = "1234567890123"
        });
        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        Assert.Equal(Regras.MensagemSenha, await MensagemDe(resposta));
    }

    [Fact] // SEG-14
    public async Task Cadastro_com_email_sem_arroba_da_400()
    {
        var resposta = await Cliente().PostAsJsonAsync("/api/v1/auth/cadastro", new
        {
            nome = "Ana Teste Souza", cpf = "000.000.000-01", email = "ana.teste.skycrew.example", senha = "TesteSkyCrew@2026"
        });
        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        Assert.Equal("E-mail inválido.", await MensagemDe(resposta));
    }

    [Fact] // SEG-14
    public async Task Aeronave_com_capacidade_negativa_da_400()
    {
        var resposta = await Cliente().SendAsync(Pedido(HttpMethod.Post, "/api/v1/aeronaves", Token(Perfis.Operacoes),
            new { prefixo = "PR-SK99", modelo = "Modelo Teste 9", capacidade = -5 }));
        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
    }

    [Fact]
    public async Task Status_de_voo_fora_da_lista_da_400()
    {
        var resposta = await Cliente().SendAsync(Pedido(HttpMethod.Patch, "/api/v1/voos/1/status", Token(Perfis.Operacoes),
            new { status = "Voando" }));
        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        Assert.Equal("Status do voo inválido.", await MensagemDe(resposta));
    }

    [Fact]
    public async Task Json_quebrado_da_400_com_mensagem()
    {
        var pedido = new HttpRequestMessage(HttpMethod.Post, "/api/v1/auth/login")
        {
            Content = new StringContent("{ isto não é json", System.Text.Encoding.UTF8, "application/json")
        };
        var resposta = await Cliente().SendAsync(pedido);
        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        Assert.Equal("Dados inválidos.", await MensagemDe(resposta));
    }

    [Fact]
    public async Task Rota_que_nao_existe_da_404_com_mensagem()
    {
        var resposta = await Cliente().SendAsync(Pedido(HttpMethod.Get, "/api/v1/nao-existe", Token(Perfis.Administrador)));
        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
        Assert.Equal("Recurso não encontrado.", await MensagemDe(resposta));
    }

    [Fact] // SEG-15: erro interno (banco fora do ar) sem detalhe
    public async Task Erro_interno_nao_mostra_detalhe()
    {
        var resposta = await Cliente().SendAsync(Pedido(HttpMethod.Get, "/api/v1/rotas", Token(Perfis.Passageiro)));
        Assert.Equal(HttpStatusCode.InternalServerError, resposta.StatusCode);
        var texto = await resposta.Content.ReadAsStringAsync();
        Assert.Equal("""{"mensagem":"Erro interno. Tente novamente mais tarde."}""", texto);
    }

    [Fact] // SEG-16
    public async Task Cors_so_aceita_o_endereco_do_Web()
    {
        async Task<HttpResponseMessage> Preflight(string origem)
        {
            var pedido = new HttpRequestMessage(HttpMethod.Options, "/api/v1/voos");
            pedido.Headers.Add("Origin", origem);
            pedido.Headers.Add("Access-Control-Request-Method", "GET");
            return await Cliente().SendAsync(pedido);
        }

        var web = await Preflight("https://localhost:5002");
        Assert.Equal("https://localhost:5002", web.Headers.GetValues("Access-Control-Allow-Origin").Single());
        Assert.Equal("true", web.Headers.GetValues("Access-Control-Allow-Credentials").Single());

        var outro = await Preflight("https://site-qualquer.example");
        Assert.False(outro.Headers.Contains("Access-Control-Allow-Origin"));
    }

    [Fact] // SEG-02: logout apaga os cookies com as flags certas
    public async Task Logout_apaga_cookies_com_Secure_HttpOnly_SameSite()
    {
        var resposta = await Cliente().PostAsync("/api/v1/auth/logout", null);
        Assert.Equal(HttpStatusCode.NoContent, resposta.StatusCode);

        var cookies = resposta.Headers.GetValues("Set-Cookie").ToList();
        foreach (var nome in new[] { "access_token", "refresh_token", "mfa_pendente" })
        {
            var cookie = cookies.Single(c => c.StartsWith(nome + "="));
            Assert.Contains("secure", cookie, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("samesite=lax", cookie, StringComparison.OrdinalIgnoreCase);
        }
        Assert.Contains(cookies, c => c.StartsWith("refresh_token=") && c.Contains("path=/api/v1/auth"));
    }

    [Fact]
    public async Task Mfa_sem_cookie_da_401()
    {
        var resposta = await Cliente().PostAsJsonAsync("/api/v1/auth/mfa", new { codigo = "K7XM4QPR" });
        Assert.Equal(HttpStatusCode.Unauthorized, resposta.StatusCode);
    }

    [Fact]
    public async Task Refresh_sem_cookie_da_401()
    {
        var resposta = await Cliente().PostAsync("/api/v1/auth/refresh", null);
        Assert.Equal(HttpStatusCode.Unauthorized, resposta.StatusCode);
    }
}

public class OpenApiTests(ApiSegurancaTests.Api api) : IClassFixture<ApiSegurancaTests.Api>
{
    [Fact]
    public async Task Descricao_openapi_lista_as_rotas()
    {
        var texto = await api.CreateClient().GetStringAsync("/openapi/v1.json");
        Assert.Contains("/api/v1/auth/login", texto);
        Assert.Contains("/api/v1/reservas/{id}/cancelar", texto);
        var saida = Environment.GetEnvironmentVariable("SKYCREW_OPENAPI_SAIDA");
        if (!string.IsNullOrEmpty(saida)) await File.WriteAllTextAsync(saida, texto);
    }
}
