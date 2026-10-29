using System.Net.Mail;
using Microsoft.Extensions.Options;
using SkyCrew.Api.Comum;

namespace SkyCrew.Api.Services;

public interface IEmailService
{
    Task EnviarCodigoAsync(string para, string codigo, string finalidade);
}

/// <summary>
/// Envia os e-mails para a caixa falsa local (Mailpit ou smtp4dev): nada sai
/// da máquina (ADR-0003, SEG-43). O código nunca vai para o log.
/// </summary>
public sealed class EmailService(IOptions<EmailOpcoes> opcoes, ILogger<EmailService> logger) : IEmailService
{
    public async Task EnviarCodigoAsync(string para, string codigo, string finalidade)
    {
        var (assunto, motivo) = finalidade switch
        {
            Finalidades.Cadastro => ("Confirme seu cadastro", "confirmar o seu cadastro no app"),
            Finalidades.PrimeiroAcesso => ("Seu primeiro acesso", "fazer o primeiro acesso e criar a sua senha"),
            Finalidades.TrocarSenha => ("Troca de senha", "trocar a sua senha"),
            Finalidades.TrocarEmail => ("Troca de e-mail", "trocar o seu e-mail"),
            _ => ("Seu código de acesso", "entrar no sistema")
        };

        var corpo =
            $"Seu código para {motivo} é: {codigo}\n\n" +
            "Ele vale por 10 minutos e só pode ser usado uma vez.\n" +
            "Se não foi você, ignore este e-mail e troque a sua senha.\n\n" +
            "Sistema acadêmico (PIM IV - UNIP). Todos os dados são fictícios.";

        using var mensagem = new MailMessage(opcoes.Value.Remetente, para, $"SkyCrew - {assunto}", corpo);
        using var cliente = new SmtpClient(opcoes.Value.Host, opcoes.Value.Porta);

        await cliente.SendMailAsync(mensagem);
        logger.LogInformation("E-mail de código enviado (finalidade {Finalidade}).", finalidade);
    }
}
