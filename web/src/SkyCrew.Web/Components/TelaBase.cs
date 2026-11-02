using Microsoft.AspNetCore.Components;
using SkyCrew.Web.Services;

namespace SkyCrew.Web.Components;

/// <summary>
/// Base das telas: guarda a mensagem de erro ou de sucesso e o "ocupado"
/// (que desliga os botões enquanto a API responde, evitando clique duplo).
/// Toda chamada à API passa por ExecutarAsync, que mostra a mensagem
/// genérica da API em vez de quebrar a tela.
/// </summary>
public abstract class TelaBase : ComponentBase
{
    protected string? Erro { get; set; }
    protected string? Sucesso { get; set; }
    protected bool Ocupado { get; set; }

    /// <summary>Roda a ação; devolve true se deu certo.</summary>
    protected async Task<bool> ExecutarAsync(Func<Task> acao, string? mensagemSucesso = null)
    {
        Ocupado = true;
        Erro = null;
        Sucesso = null;
        try
        {
            await acao();
            Sucesso = mensagemSucesso;
            return true;
        }
        catch (FalhaApi falha)
        {
            Erro = falha.Message;
            return false;
        }
        catch (HttpRequestException)
        {
            Erro = FalhaApi.SemConexao;
            return false;
        }
        finally
        {
            Ocupado = false;
        }
    }

    /// <summary>Recarrega a lista sem apagar a mensagem de sucesso da ação anterior.</summary>
    protected async Task RecarregarMantendoMensagemAsync(Func<Task> carregar)
    {
        var mensagem = Sucesso;
        await carregar();
        if (Erro is null)
            Sucesso = mensagem;
    }

    /// <summary>Limpa as mensagens (ex: ao abrir ou fechar um formulário).</summary>
    protected void LimparMensagens()
    {
        Erro = null;
        Sucesso = null;
    }
}
