using System.ComponentModel.DataAnnotations;
using SkyCrew.Api.Comum;

namespace SkyCrew.Api.Contratos;

// Aeronaves, rotas, destinos, passageiros, funcionários e usuários
// (docs/api-contract.md, "Endpoints").

public sealed class AtivoRequest
{
    [Required(ErrorMessage = "Informe se está ativo (true ou false).")]
    public bool? Ativo { get; init; }
}

// ---------------------------------------------------------------- Aeronaves

public sealed class AeronaveRequest
{
    [Required(ErrorMessage = "Informe o prefixo.")]
    [StringLength(10, ErrorMessage = "O prefixo pode ter até 10 caracteres.")]
    public string? Prefixo { get; init; }

    [Required(ErrorMessage = "Informe o modelo.")]
    [StringLength(60, ErrorMessage = "O modelo pode ter até 60 caracteres.")]
    public string? Modelo { get; init; }

    [Required(ErrorMessage = "Informe a capacidade.")]
    [Range(1, 1000, ErrorMessage = "A capacidade precisa ser de 1 a 1000 lugares.")]
    public int? Capacidade { get; init; }
}

public sealed record AeronaveDto(int Id, string Prefixo, string Modelo, int Capacidade, bool Ativo);

// ---------------------------------------------------------------- Destinos

public sealed record DestinoDto(int Id, string Cidade, string? TextoCultura, bool Ativo);

// ---------------------------------------------------------------- Rotas

public sealed class RotaRequest
{
    [Required(ErrorMessage = "Informe a cidade de origem.")]
    [StringLength(100, ErrorMessage = "A cidade pode ter até 100 caracteres.")]
    public string? CidadeOrigem { get; init; }

    [Required(ErrorMessage = "Informe o destino.")]
    [Range(1, int.MaxValue, ErrorMessage = "Destino inválido.")]
    public int? DestinoId { get; init; }

    [Required(ErrorMessage = "Informe o preço base.")]
    [Range(typeof(decimal), "0", "99999999.99", ErrorMessage = "Preço base inválido.")]
    public decimal? PrecoBase { get; init; }
}

public sealed record RotaDto(int Id, string CidadeOrigem, int DestinoId, string CidadeDestino, decimal PrecoBase, bool Ativo);

// ---------------------------------------------------------------- Passageiros

/// <summary>GET /passageiros/me.</summary>
public sealed record MeuCadastroDto(int Id, string Nome, string? NomeSocial, string Cpf, string Email);

/// <summary>GET /passageiros e /passageiros/{id}. CPF só com números (ex: "00000000001").</summary>
public sealed record PassageiroDto(int Id, string Nome, string? NomeSocial, string Cpf, string Email, bool Ativo);

public sealed class MeuCadastroRequest
{
    [Required(ErrorMessage = "Informe o nome.")]
    [StringLength(150, ErrorMessage = "O nome pode ter até 150 caracteres.")]
    public string? Nome { get; init; }

    [StringLength(150, ErrorMessage = "O nome social pode ter até 150 caracteres.")]
    public string? NomeSocial { get; init; }
}

// ---------------------------------------------------------------- Funcionários

public sealed class FuncionarioRequest
{
    [Required(ErrorMessage = "Informe o nome.")]
    [StringLength(150, ErrorMessage = "O nome pode ter até 150 caracteres.")]
    public string? Nome { get; init; }

    [Required(ErrorMessage = "Informe o cargo.")]
    [StringLength(60, ErrorMessage = "O cargo pode ter até 60 caracteres.")]
    public string? Cargo { get; init; }

    [Required(ErrorMessage = "Informe a matrícula.")]
    [StringLength(20, ErrorMessage = "A matrícula pode ter até 20 caracteres.")]
    public string? Matricula { get; init; }

    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    [StringLength(254, ErrorMessage = "E-mail inválido.")]
    public string? Email { get; init; }

    [Required(ErrorMessage = "Informe o perfil.")]
    [UmDosValores(Perfis.Atendente, Perfis.Operacoes, Perfis.Administrativo, Perfis.Financeiro,
        Perfis.Diretoria, Perfis.Administrador, ErrorMessage = "Perfil inválido.")]
    public string? Perfil { get; init; }
}

public sealed class FuncionarioAlterarRequest
{
    [Required(ErrorMessage = "Informe o nome.")]
    [StringLength(150, ErrorMessage = "O nome pode ter até 150 caracteres.")]
    public string? Nome { get; init; }

    [Required(ErrorMessage = "Informe o cargo.")]
    [StringLength(60, ErrorMessage = "O cargo pode ter até 60 caracteres.")]
    public string? Cargo { get; init; }

    [Required(ErrorMessage = "Informe a matrícula.")]
    [StringLength(20, ErrorMessage = "A matrícula pode ter até 20 caracteres.")]
    public string? Matricula { get; init; }

    [Required(ErrorMessage = "Informe o perfil.")]
    [UmDosValores(Perfis.Atendente, Perfis.Operacoes, Perfis.Administrativo, Perfis.Financeiro,
        Perfis.Diretoria, Perfis.Administrador, ErrorMessage = "Perfil inválido.")]
    public string? Perfil { get; init; }
}

public sealed record FuncionarioDto(int Id, string Nome, string Cargo, string Matricula, string Email, string Perfil, bool Ativo);

// ---------------------------------------------------------------- Usuários (TI)

public sealed class StatusContaRequest
{
    [Required(ErrorMessage = "Informe o status.")]
    [UmDosValores(StatusConta.Ativo, StatusConta.Bloqueado, ErrorMessage = "O status precisa ser Ativo ou Bloqueado.")]
    public string? Status { get; init; }
}
