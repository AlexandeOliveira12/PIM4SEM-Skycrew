using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using SkyCrew.Api.Entities;

namespace SkyCrew.Api.Data;

/// <summary>
/// Mapeamento das tabelas criadas pelos scripts de database/migrations.
/// O EF Core não cria nem muda o banco (ADR-0004): só lê o que os scripts criaram.
/// Só os Repositories usam esta classe (ADR-0001).
/// </summary>
/// <remarks>
/// As entidades têm propriedades com "private set" e um construtor privado sem
/// parâmetros (Aula 1, encapsulamento). O EF Core consegue usar os dois: ele
/// grava nas propriedades e chama o construtor privado por conta própria ao
/// montar os objetos lidos do banco.
/// </remarks>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Passageiro> Passageiros => Set<Passageiro>();
    public DbSet<Funcionario> Funcionarios => Set<Funcionario>();
    public DbSet<Aeronave> Aeronaves => Set<Aeronave>();
    public DbSet<Destino> Destinos => Set<Destino>();
    public DbSet<Rota> Rotas => Set<Rota>();
    public DbSet<Voo> Voos => Set<Voo>();
    public DbSet<Tripulacao> Tripulacoes => Set<Tripulacao>();
    public DbSet<Reserva> Reservas => Set<Reserva>();
    public DbSet<ReservaLog> ReservaLogs => Set<ReservaLog>();
    public DbSet<Despesa> Despesas => Set<Despesa>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<CodigoVerificacao> CodigosVerificacao => Set<CodigoVerificacao>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configuracao)
    {
        // Todas as datas são UTC (contrato, "Datas"). Sem isso, o EF devolve
        // DateTime sem fuso e o JSON sai sem o "Z" no fim.
        configuracao.Properties<DateTime>().HaveConversion<ConversorUtc>();
        configuracao.Properties<DateTime?>().HaveConversion<ConversorUtcNulo>();
        configuracao.Properties<decimal>().HavePrecision(10, 2);
    }

    protected override void OnModelCreating(ModelBuilder modelo)
    {
        modelo.Entity<Usuario>(e =>
        {
            e.ToTable("Usuario");
            e.Property(x => x.Email).HasMaxLength(254);
            e.Property(x => x.SenhaHash).HasMaxLength(256);
            e.Property(x => x.Perfil).HasMaxLength(20);
            e.Property(x => x.Status).HasMaxLength(10);
            // Propriedades calculadas (não são colunas)
            e.Ignore(x => x.NomeExibicao);
            e.Ignore(x => x.CadastroAtivo);
            e.Ignore(x => x.ContaAtiva);
        });

        modelo.Entity<Passageiro>(e =>
        {
            e.ToTable("Passageiro");
            e.Property(x => x.Nome).HasMaxLength(150);
            e.Property(x => x.NomeSocial).HasMaxLength(150);
            // char(11): sem isso o EF manda nvarchar e o índice do CPF não é usado
            e.Property(x => x.Cpf).HasMaxLength(11).IsUnicode(false).IsFixedLength();
            e.HasOne(x => x.Usuario).WithOne(u => u.Passageiro).HasForeignKey<Passageiro>(x => x.UsuarioId);
        });

        modelo.Entity<Funcionario>(e =>
        {
            e.ToTable("Funcionario");
            e.Property(x => x.Nome).HasMaxLength(150);
            e.Property(x => x.Cargo).HasMaxLength(60);
            e.Property(x => x.Matricula).HasMaxLength(20);
            e.HasOne(x => x.Usuario).WithOne(u => u.Funcionario).HasForeignKey<Funcionario>(x => x.UsuarioId);
        });

        modelo.Entity<Aeronave>(e =>
        {
            e.ToTable("Aeronave");
            e.Property(x => x.Prefixo).HasMaxLength(10);
            e.Property(x => x.Modelo).HasMaxLength(60);
        });

        modelo.Entity<Destino>(e =>
        {
            e.ToTable("Destino");
            e.Property(x => x.Cidade).HasMaxLength(100);
            e.Property(x => x.TextoCultura).HasMaxLength(500);
        });

        modelo.Entity<Rota>(e =>
        {
            e.ToTable("Rota");
            e.Property(x => x.CidadeOrigem).HasMaxLength(100);
            e.HasOne(x => x.Destino).WithMany().HasForeignKey(x => x.DestinoId);
        });

        modelo.Entity<Voo>(e =>
        {
            // Tabela com trigger: sem HasTrigger o SaveChanges falha (ADR-0004)
            e.ToTable("Voo", t => t.HasTrigger("tr_Voo_CancelarReservas"));
            e.Property(x => x.Numero).HasMaxLength(10);
            e.Property(x => x.Status).HasMaxLength(12);
            e.HasOne(x => x.Rota).WithMany().HasForeignKey(x => x.RotaId);
            e.HasOne(x => x.Aeronave).WithMany().HasForeignKey(x => x.AeronaveId);
            e.HasMany(x => x.Reservas).WithOne(r => r.Voo).HasForeignKey(r => r.VooId);
            // Voo.Reservas é só leitura por fora; o EF preenche a List privada "reservas".
            e.Navigation(x => x.Reservas).HasField("reservas").UsePropertyAccessMode(PropertyAccessMode.Field);
        });

        modelo.Entity<Tripulacao>(e =>
        {
            e.ToTable("Tripulacao");
            e.Property(x => x.Funcao).HasMaxLength(12);
        });

        modelo.Entity<Reserva>(e =>
        {
            e.ToTable("Reserva", t => t.HasTrigger("tr_Reserva_Auditoria"));
            e.Property(x => x.FormaPagamento).HasMaxLength(20);
            e.Property(x => x.Status).HasMaxLength(10);
            e.Property(x => x.CodigoEmbarque).HasMaxLength(12);
            e.HasOne(x => x.Passageiro).WithMany().HasForeignKey(x => x.PassageiroId);
        });

        modelo.Entity<ReservaLog>(e =>
        {
            e.ToTable("ReservaLog");
            e.Property(x => x.Acao).HasMaxLength(20);
        });

        modelo.Entity<Despesa>(e =>
        {
            e.ToTable("Despesa");
            e.Property(x => x.Descricao).HasMaxLength(200);
            e.Property(x => x.Categoria).HasMaxLength(50);
        });

        modelo.Entity<RefreshToken>(e =>
        {
            e.ToTable("RefreshToken");
            e.Property(x => x.TokenHash).HasMaxLength(32).IsFixedLength();
            e.HasOne(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioId);
            e.HasOne(x => x.SubstituidoPor).WithMany().HasForeignKey(x => x.SubstituidoPorId);
            e.Ignore(x => x.EstaRevogado);
        });

        modelo.Entity<CodigoVerificacao>(e =>
        {
            e.ToTable("CodigoVerificacao");
            e.Property(x => x.Finalidade).HasMaxLength(15);
            e.Property(x => x.CodigoHash).HasMaxLength(32).IsFixedLength();
            e.Property(x => x.DesafioHash).HasMaxLength(32).IsFixedLength();
            e.HasOne(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioId);
            e.Ignore(x => x.PodeReenviar);
        });
    }

    private sealed class ConversorUtc() : ValueConverter<DateTime, DateTime>(
        v => ParaUtc(v),
        v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

    private sealed class ConversorUtcNulo() : ValueConverter<DateTime?, DateTime?>(
        v => v.HasValue ? ParaUtc(v.Value) : v,
        v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : v);

    /// <summary>Data sem fuso é tratada como UTC (o contrato só aceita UTC).</summary>
    internal static DateTime ParaUtc(DateTime valor) => valor.Kind switch
    {
        DateTimeKind.Utc => valor,
        DateTimeKind.Local => valor.ToUniversalTime(),
        _ => DateTime.SpecifyKind(valor, DateTimeKind.Utc)
    };
}
