using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using SkyCrew.Web;
using SkyCrew.Web.Services;

// SkyCrew.Web - telas do Web em Blazor WebAssembly (ADR-0001, item 3).
// Roda no navegador e só fala com a SkyCrew.Api, nunca com o banco.

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Endereço da API: wwwroot/appsettings.json (não é segredo; vai para o navegador).
var urlApi = builder.Configuration["Api:Url"]
    ?? throw new InvalidOperationException("Configuração ausente: Api:Url em wwwroot/appsettings.json.");

// Quem está logado (só nome e perfil; os tokens ficam nos cookies HttpOnly).
builder.Services.AddScoped<EstadoAutenticacao>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<EstadoAutenticacao>());
builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();

// Um HttpClient para a API, com o handler que manda os cookies e renova o login.
builder.Services.AddScoped<ApiCredenciaisHandler>();
builder.Services.AddScoped(sp => new HttpClient(sp.GetRequiredService<ApiCredenciaisHandler>().ComInterno())
{
    BaseAddress = new Uri(urlApi)
});

// Clientes da API, um por módulo (web/CLAUDE.md, "Convenções").
builder.Services.AddScoped<AuthApi>();
builder.Services.AddScoped<DashboardApi>();
builder.Services.AddScoped<AeronavesApi>();
builder.Services.AddScoped<RotasApi>();
builder.Services.AddScoped<VoosApi>();
builder.Services.AddScoped<ReservasApi>();
builder.Services.AddScoped<PassageirosApi>();
builder.Services.AddScoped<FuncionariosApi>();
builder.Services.AddScoped<UsuariosApi>();

await builder.Build().RunAsync();

static class HandlerExtensoes
{
    /// <summary>Liga o handler ao handler padrão do navegador (fetch).</summary>
    public static DelegatingHandler ComInterno(this DelegatingHandler handler)
    {
        handler.InnerHandler ??= new HttpClientHandler();
        return handler;
    }
}
