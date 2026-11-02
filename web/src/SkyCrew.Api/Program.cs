using System.Text.Encodings.Web;
using System.Text.Unicode;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SkyCrew.Api.Comum;
using SkyCrew.Api.Data;
using SkyCrew.Api.Endpoints;
using SkyCrew.Api.Entities;
using SkyCrew.Api.Repositories;
using SkyCrew.Api.Services;

// SkyCrew.Api - API REST usada pelo Web (Blazor) e pelo app (Flutter).
// Decisões: ADR-0001 (camadas), ADR-0002 e ADR-0003 (autenticação),
// ADR-0004 (banco), ADR-0005 (configuração por variável de ambiente).

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

// ------------------------------------------------------------------ Configuração
// Segredos só por variável de ambiente (ou user-secrets em desenvolvimento).
// Sem eles a API não sobe, com uma mensagem dizendo o que falta.
var jwt = config.GetSection(JwtOpcoes.Secao).Get<JwtOpcoes>() ?? new JwtOpcoes();
var mfa = config.GetSection(MfaOpcoes.Secao).Get<MfaOpcoes>() ?? new MfaOpcoes();
var cors = config.GetSection(CorsOpcoes.Secao).Get<CorsOpcoes>() ?? new CorsOpcoes();
var conexao = config.GetConnectionString("SkyCrew");

Exigir(jwt.Chave.Length >= 32, "Jwt__Chave (pelo menos 32 caracteres)");
Exigir(mfa.ChaveHmac.Length >= 32, "Mfa__ChaveHmac (pelo menos 32 caracteres)");
Exigir(!string.IsNullOrWhiteSpace(conexao), "ConnectionStrings__SkyCrew");

builder.Services.Configure<JwtOpcoes>(config.GetSection(JwtOpcoes.Secao));
builder.Services.Configure<MfaOpcoes>(config.GetSection(MfaOpcoes.Secao));
builder.Services.Configure<EmailOpcoes>(config.GetSection(EmailOpcoes.Secao));

// JSON em camelCase (padrão) e com acentos legíveis ("Concluído", não "Concluído").
builder.Services.ConfigureHttpJsonOptions(o =>
    o.SerializerOptions.Encoder = JavaScriptEncoder.Create(UnicodeRanges.All));

// ------------------------------------------------------------------ Banco
builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<SessionContextInterceptor>();
builder.Services.AddDbContext<AppDbContext>((sp, o) => o
    .UseSqlServer(conexao)
    .AddInterceptors(sp.GetRequiredService<SessionContextInterceptor>()));

builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<ISessaoRepository, SessaoRepository>();
builder.Services.AddScoped<IPassageiroRepository, PassageiroRepository>();
builder.Services.AddScoped<IFuncionarioRepository, FuncionarioRepository>();
builder.Services.AddScoped<IAeronaveRepository, AeronaveRepository>();
builder.Services.AddScoped<IDestinoRepository, DestinoRepository>();
builder.Services.AddScoped<IRotaRepository, RotaRepository>();
builder.Services.AddScoped<IVooRepository, VooRepository>();
builder.Services.AddScoped<IReservaRepository, ReservaRepository>();
builder.Services.AddScoped<IDashboardRepository, DashboardRepository>();

// ------------------------------------------------------------------ Services
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.Configure<PasswordHasherOptions>(o => o.IterationCount = 210_000);   // ADR-0002
builder.Services.AddSingleton<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
builder.Services.AddSingleton<CodigoService>();
builder.Services.AddSingleton<TokenService>();
builder.Services.AddSingleton<IEmailService, EmailService>();

builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<AeronaveService>();
builder.Services.AddScoped<DestinoService>();
builder.Services.AddScoped<RotaService>();
builder.Services.AddScoped<VooService>();
builder.Services.AddScoped<PassageiroService>();
builder.Services.AddScoped<FuncionarioService>();
builder.Services.AddScoped<UsuarioService>();
builder.Services.AddScoped<ReservaService>();
builder.Services.AddScoped<DashboardService>();

// ------------------------------------------------------------------ Segurança
// JWT lido do cookie access_token, nunca do header Authorization (ADR-0002).
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.MapInboundClaims = false;   // mantém os nomes "sub" e "perfil"
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = jwt.Emissor,
            ValidAudience = jwt.Publico,
            IssuerSigningKey = TokenService.Chave(jwt),
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            ClockSkew = TimeSpan.FromSeconds(30),
            NameClaimType = UsuarioLogado.ClaimId,
            RoleClaimType = UsuarioLogado.ClaimPerfil
        };
        o.Events = new JwtBearerEvents
        {
            OnMessageReceived = c =>
            {
                // Sem o cookie, para aqui: se o Token ficasse vazio, o ASP.NET
                // leria o header Authorization: Bearer, que o ADR-0002 proíbe.
                var token = c.Request.Cookies[AuthEndpoints.CookieAccess];
                if (string.IsNullOrEmpty(token))
                    c.NoResult();
                else
                    c.Token = token;
                return Task.CompletedTask;
            },
            OnChallenge = async c =>
            {
                c.HandleResponse();
                c.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await c.Response.WriteAsJsonAsync(new Mensagem("Faça login para continuar."));
            },
            OnForbidden = async c =>
            {
                c.Response.StatusCode = StatusCodes.Status403Forbidden;
                await c.Response.WriteAsJsonAsync(new Mensagem("Você não tem permissão para esta ação."));
            }
        };
    });

// Toda rota exige login, a não ser as marcadas com AllowAnonymous ("Público" no contrato).
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

// Só o endereço do Web, com cookies (ADR-0001, item 3). O app não usa CORS.
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p
    .WithOrigins(cors.OrigemWeb)
    .AllowCredentials()
    .AllowAnyHeader()
    .WithMethods("GET", "POST", "PUT", "PATCH")));

builder.Services.AdicionarLimites();
builder.Services.AddOpenApi();

// ------------------------------------------------------------------ Pipeline
var app = builder.Build();

app.UsarTratamentoDeErros();

// Cabeçalhos de segurança (bateria de testes de 02/11/2026). A API só devolve
// JSON: nada pode ser aberto dentro de outro site (clickjacking), o navegador não
// "adivinha" o tipo do conteúdo e nenhum endereço vaza para outro site.
app.Use(async (contexto, proximo) =>
{
    var cabecalhos = contexto.Response.Headers;
    cabecalhos["X-Content-Type-Options"] = "nosniff";
    cabecalhos["X-Frame-Options"] = "DENY";
    cabecalhos["Referrer-Policy"] = "no-referrer";
    cabecalhos["Content-Security-Policy"] = "default-src 'none'; frame-ancestors 'none'";
    await proximo();
});
if (!app.Environment.IsDevelopment())
    app.UseHsts();
app.UseHttpsRedirection();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

// Descrição das rotas para o Web e o app (só em desenvolvimento): /openapi/v1.json
if (app.Environment.IsDevelopment())
    app.MapOpenApi().AllowAnonymous();

// Usado pelo Docker e pelo monitoramento (ADR-0005). Fora do /api/v1.
app.MapGet("/health", () => Results.Ok(new { status = "ok" })).AllowAnonymous().WithTags("Saúde");

var api = app.MapGroup("/api/v1");
api.MapAuthEndpoints();
api.MapCadastrosEndpoints();
api.MapOperacaoEndpoints();

app.Run();

static void Exigir(bool ok, string variavel)
{
    if (!ok)
        throw new InvalidOperationException(
            $"Configuração ausente: {variavel}. Veja web/src/README.md, seção \"Configuração\".");
}

/// <summary>Visível para os testes de integração.</summary>
public partial class Program;
