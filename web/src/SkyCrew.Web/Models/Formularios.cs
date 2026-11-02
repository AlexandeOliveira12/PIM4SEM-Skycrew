using System.ComponentModel.DataAnnotations;

namespace SkyCrew.Web.Models;

// Campos dos formulários. A validação aqui só ajuda quem digita (mesmos
// limites da API, Contratos/ da SkyCrew.Api): a API confere tudo de novo e é
// ela quem decide (docs/10-seguranca.md, SEG-14).

public sealed class LoginFormulario
{
    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "Digite um e-mail válido, ex: ana.teste@skycrew.example.")]
    public string Email { get; set; } = "";

    // Sem regra de tamanho no login: a mensagem de erro tem de ser genérica.
    [Required(ErrorMessage = "Informe a senha.")]
    public string Senha { get; set; } = "";
}

public sealed class CodigoFormulario
{
    // Código do MFA: 8 caracteres, letras maiúsculas e números (ADR-0003).
    [Required(ErrorMessage = "Informe o código.")]
    [StringLength(8, MinimumLength = 8, ErrorMessage = "O código tem 8 caracteres.")]
    public string Codigo { get; set; } = "";
}

/// <summary>Primeiro acesso do funcionário: cria a senha com o código do e-mail.</summary>
public sealed class PrimeiroAcessoFormulario : IValidatableObject
{
    public const int SenhaMinimo = 14;
    public const int SenhaMaximo = 64;
    public const string MensagemSenha = "A senha precisa ter de 14 a 64 caracteres.";

    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "Digite um e-mail válido, ex: ana.teste@skycrew.example.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Informe o código.")]
    [StringLength(8, MinimumLength = 8, ErrorMessage = "O código tem 8 caracteres.")]
    public string Codigo { get; set; } = "";

    // ADR-0002: de 14 a 64 caracteres, qualquer caractere, sem outras regras.
    [Required(ErrorMessage = MensagemSenha)]
    [StringLength(SenhaMaximo, MinimumLength = SenhaMinimo, ErrorMessage = MensagemSenha)]
    public string Senha { get; set; } = "";

    [Required(ErrorMessage = "Repita a senha.")]
    public string ConfirmarSenha { get; set; } = "";

    public IEnumerable<ValidationResult> Validate(ValidationContext contexto)
    {
        if (Senha != ConfirmarSenha)
            yield return new ValidationResult("As duas senhas não são iguais.", [nameof(ConfirmarSenha)]);
    }
}

public sealed class AeronaveFormulario
{
    [Required(ErrorMessage = "Informe o prefixo.")]
    [StringLength(10, ErrorMessage = "O prefixo pode ter até 10 caracteres.")]
    public string Prefixo { get; set; } = "";

    [Required(ErrorMessage = "Informe o modelo.")]
    [StringLength(60, ErrorMessage = "O modelo pode ter até 60 caracteres.")]
    public string Modelo { get; set; } = "";

    [Required(ErrorMessage = "Informe a capacidade.")]
    [Range(1, 1000, ErrorMessage = "A capacidade precisa ser de 1 a 1000 lugares.")]
    public int? Capacidade { get; set; }
}

public sealed class RotaFormulario
{
    [Required(ErrorMessage = "Informe a cidade de origem.")]
    [StringLength(100, ErrorMessage = "A cidade pode ter até 100 caracteres.")]
    public string CidadeOrigem { get; set; } = "";

    [Required(ErrorMessage = "Escolha o destino.")]
    [Range(1, int.MaxValue, ErrorMessage = "Escolha o destino.")]
    public int? DestinoId { get; set; }

    [Required(ErrorMessage = "Informe o preço base.")]
    // Limites lidos com ponto (cultura invariável): o navegador em português usa vírgula.
    [Range(typeof(decimal), "0", "99999999.99", ErrorMessage = "O preço base precisa ser de R$ 0,00 a R$ 99.999.999,99.",
        ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
    public decimal? PrecoBase { get; set; }
}

/// <summary>Horários digitados no horário de Brasília; viram UTC só no envio.</summary>
public sealed class VooFormulario : IValidatableObject
{
    [Required(ErrorMessage = "Informe o número do voo, ex: SKY-1001.")]
    [StringLength(10, ErrorMessage = "O número do voo pode ter até 10 caracteres.")]
    public string Numero { get; set; } = "";

    [Required(ErrorMessage = "Escolha a rota.")]
    [Range(1, int.MaxValue, ErrorMessage = "Escolha a rota.")]
    public int? RotaId { get; set; }

    [Required(ErrorMessage = "Escolha a aeronave.")]
    [Range(1, int.MaxValue, ErrorMessage = "Escolha a aeronave.")]
    public int? AeronaveId { get; set; }

    [Required(ErrorMessage = "Informe a partida.")]
    public DateTime? Partida { get; set; }

    [Required(ErrorMessage = "Informe a chegada.")]
    public DateTime? Chegada { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext contexto)
    {
        if (Partida is not null && Chegada is not null && Chegada <= Partida)
            yield return new ValidationResult("A chegada precisa ser depois da partida.", [nameof(Chegada)]);
    }
}

public sealed class FuncionarioFormulario
{
    [Required(ErrorMessage = "Informe o nome.")]
    [StringLength(150, ErrorMessage = "O nome pode ter até 150 caracteres.")]
    public string Nome { get; set; } = "";

    [Required(ErrorMessage = "Informe o cargo.")]
    [StringLength(60, ErrorMessage = "O cargo pode ter até 60 caracteres.")]
    public string Cargo { get; set; } = "";

    [Required(ErrorMessage = "Informe a matrícula.")]
    [StringLength(20, ErrorMessage = "A matrícula pode ter até 20 caracteres.")]
    public string Matricula { get; set; } = "";

    // Só no cadastro: o e-mail não muda pelo PUT (contrato).
    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "Digite um e-mail válido, ex: joao.teste@skycrew.example.")]
    [StringLength(254, ErrorMessage = "E-mail inválido.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Escolha o perfil.")]
    public string Perfil { get; set; } = "";
}

/// <summary>
/// Passageiro e voo são escolhidos nos passos 1 e 2 da tela (fora do formulário)
/// e copiados para cá na confirmação; por isso não têm [Required] aqui (com ele,
/// a validação falhava sem mostrar mensagem: achado em 02/11/2026).
/// </summary>
public sealed class ReservaFormulario
{
    public int? PassageiroId { get; set; }

    public int? VooId { get; set; }

    [Required(ErrorMessage = "Escolha a forma de pagamento.")]
    public string FormaPagamento { get; set; } = "";
}
