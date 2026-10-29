using System.ComponentModel.DataAnnotations;
using SkyCrew.Api.Comum;

namespace SkyCrew.Api.Contratos;

// Objetos das rotas /api/v1/auth (docs/api-contract.md, "Autenticação").
// Campos que não estão aqui são ignorados (ex: "perfil" no cadastro, SEG-13).

public sealed class LoginRequest
{
    [Required(ErrorMessage = "Informe o e-mail e a senha.")]
    [StringLength(254, ErrorMessage = "Credenciais inválidas.")]
    public string? Email { get; init; }

    // Limite alto só para evitar texto gigante no cálculo do hash.
    [Required(ErrorMessage = "Informe o e-mail e a senha.")]
    [StringLength(256, ErrorMessage = "Credenciais inválidas.")]
    public string? Senha { get; init; }
}

public sealed class MfaRequest
{
    [Required(ErrorMessage = "Informe o código.")]
    [StringLength(8, MinimumLength = 8, ErrorMessage = "O código tem 8 caracteres.")]
    public string? Codigo { get; init; }
}

public sealed class ReenviarCodigoRequest
{
    /// <summary>Só na conta pendente (cadastro ou primeiro acesso).</summary>
    [StringLength(254)]
    public string? Email { get; init; }
}

public sealed class CadastroRequest
{
    [Required(ErrorMessage = "Informe o nome.")]
    [StringLength(150, ErrorMessage = "O nome pode ter até 150 caracteres.")]
    public string? Nome { get; init; }

    [StringLength(150, ErrorMessage = "O nome social pode ter até 150 caracteres.")]
    public string? NomeSocial { get; init; }

    [Required(ErrorMessage = "Informe o CPF.")]
    [StringLength(14, ErrorMessage = "CPF inválido.")]
    public string? Cpf { get; init; }

    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    [StringLength(254, ErrorMessage = "E-mail inválido.")]
    public string? Email { get; init; }

    [Required(ErrorMessage = Regras.MensagemSenha)]
    [StringLength(Regras.SenhaMaximo, MinimumLength = Regras.SenhaMinimo, ErrorMessage = Regras.MensagemSenha)]
    public string? Senha { get; init; }
}

public sealed class ConfirmarCadastroRequest
{
    [Required(ErrorMessage = "Informe o e-mail.")]
    [StringLength(254)]
    public string? Email { get; init; }

    [Required(ErrorMessage = "Informe o código.")]
    [StringLength(8, MinimumLength = 8, ErrorMessage = "O código tem 8 caracteres.")]
    public string? Codigo { get; init; }
}

public sealed class PrimeiroAcessoRequest
{
    [Required(ErrorMessage = "Informe o e-mail.")]
    [StringLength(254)]
    public string? Email { get; init; }

    [Required(ErrorMessage = "Informe o código.")]
    [StringLength(8, MinimumLength = 8, ErrorMessage = "O código tem 8 caracteres.")]
    public string? Codigo { get; init; }

    [Required(ErrorMessage = Regras.MensagemSenha)]
    [StringLength(Regras.SenhaMaximo, MinimumLength = Regras.SenhaMinimo, ErrorMessage = Regras.MensagemSenha)]
    public string? Senha { get; init; }
}

/// <summary>Resposta do login concluído: { id, nome, perfil }. O id é o do usuário.</summary>
public sealed record UsuarioResumo(int Id, string Nome, string Perfil);

/// <summary>Resposta do primeiro passo do login: { etapa: "mfa" }.</summary>
public sealed record EtapaLogin(string Etapa);
