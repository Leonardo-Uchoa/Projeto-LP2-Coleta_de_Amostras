using API.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Funcionario> Funcionarios => Set<Funcionario>();

    public DbSet<Amostra> Amostras => Set<Amostra>();
    public DbSet<AmostraSuco> AmostrasSuco => Set<AmostraSuco>();
    public DbSet<AmostraExtracao> AmostrasExtracao => Set<AmostraExtracao>();

    public DbSet<Pedido> Pedidos => Set<Pedido>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Funcionario>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Nome).HasMaxLength(120).IsRequired();
            b.Property(x => x.Matricula).HasMaxLength(50).IsRequired();
            b.Property(x => x.Email).HasMaxLength(120).IsRequired();
            b.HasIndex(x => x.Matricula).IsUnique();
        });

        modelBuilder.Entity<Amostra>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Nome).HasMaxLength(120).IsRequired();
            b.Property(x => x.Lote).HasMaxLength(80).IsRequired();
            b.Property(x => x.Validade).IsRequired();
            b.Property(x => x.TamanhoEmMl).IsRequired();

            b.HasOne(x => x.FuncionarioQueGuardou)
                .WithMany()
                .HasForeignKey(x => x.FuncionarioQueGuardouId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // TPH (Amostra -> Suco/Extracao)
        modelBuilder.Entity<Amostra>()
            .HasDiscriminator<string>("TipoAmostra")
            .HasValue<AmostraSuco>("Suco")
            .HasValue<AmostraExtracao>("Extracao");

        // tamanho do discriminador (shadow property)
        modelBuilder.Entity<Amostra>()
            .Property<string>("TipoAmostra")
            .HasMaxLength(20);

        // Pedido (2 FKs para Funcionario) — configura explicitamente pra não criar shadow property
        modelBuilder.Entity<Pedido>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.CriadoEm).IsRequired();
            b.Property(x => x.LoteAmostra).HasMaxLength(80).IsRequired();
            b.Property(x => x.LocalNumero).IsRequired();
            b.Property(x => x.Quantidade).IsRequired();

            b.HasOne(x => x.Solicitante)
                .WithMany()
                .HasForeignKey(x => x.SolicitanteId)
                .OnDelete(DeleteBehavior.Restrict);

            b.HasOne(x => x.FuncionarioQueVaiRetirar)
                .WithMany()
                .HasForeignKey(x => x.FuncionarioQueVaiRetirarId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
