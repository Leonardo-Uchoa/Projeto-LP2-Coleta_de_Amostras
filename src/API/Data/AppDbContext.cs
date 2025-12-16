using API.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Funcionario> Funcionarios => Set<Funcionario>();
    public DbSet<Amostra> Amostras => Set<Amostra>();
    public DbSet<AmostraEnvase> AmostrasEnvase => Set<AmostraEnvase>();
    public DbSet<AmostraExtracao> AmostrasExtracao => Set<AmostraExtracao>();
    public DbSet<EtiquetaAnalise> EtiquetasAnalise => Set<EtiquetaAnalise>();

    public DbSet<SalaContraProva> SalasContraProva => Set<SalaContraProva>();
    public DbSet<Prateleira> Prateleiras => Set<Prateleira>();
    public DbSet<CaixaContraProva> CaixasContraProva => Set<CaixaContraProva>();

    public DbSet<CamaraFria> CamarasFrias => Set<CamaraFria>();
    public DbSet<CaixaCamaraFria> CaixasCamaraFria => Set<CaixaCamaraFria>();

    public DbSet<PedidoRetirada> PedidosRetirada => Set<PedidoRetirada>();
    public DbSet<PedidoItem> PedidoItens => Set<PedidoItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Herança (TPH): Amostra -> Envase/Extracao
        modelBuilder.Entity<Amostra>()
            .HasDiscriminator<string>("TipoAmostra")
            .HasValue<Amostra>("Amostra")
            .HasValue<AmostraEnvase>("Envase")
            .HasValue<AmostraExtracao>("Extracao");

        // Unicidade útil
        modelBuilder.Entity<Funcionario>().HasIndex(f => f.Matricula).IsUnique();
        modelBuilder.Entity<Funcionario>().HasIndex(f => f.Email).IsUnique();

        // Funcionário guarda amostras
        modelBuilder.Entity<Amostra>()
            .HasOne(a => a.FuncionarioQueGuardou)
            .WithMany(f => f.AmostrasGuardadas)
            .HasForeignKey(a => a.FuncionarioQueGuardouId)
            .OnDelete(DeleteBehavior.Restrict);

        // Contra-prova
        modelBuilder.Entity<SalaContraProva>()
            .HasMany(s => s.Prateleiras)
            .WithOne(p => p.SalaContraProva)
            .HasForeignKey(p => p.SalaContraProvaId);

        modelBuilder.Entity<Prateleira>()
            .HasMany(p => p.Caixas)
            .WithOne(c => c.Prateleira)
            .HasForeignKey(c => c.PrateleiraId);

        modelBuilder.Entity<CaixaContraProva>()
            .HasMany(c => c.AmostrasEnvase)
            .WithOne(a => a.CaixaContraProva)
            .HasForeignKey(a => a.CaixaContraProvaId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Prateleira>()
            .HasMany(p => p.AmostrasEnvase)
            .WithOne(a => a.Prateleira)
            .HasForeignKey(a => a.PrateleiraId)
            .OnDelete(DeleteBehavior.Restrict);

        // Câmara fria
        modelBuilder.Entity<CamaraFria>()
            .HasMany(c => c.Caixas)
            .WithOne(cc => cc.CamaraFria)
            .HasForeignKey(cc => cc.CamaraFriaId);

        modelBuilder.Entity<CaixaCamaraFria>()
            .HasMany(c => c.AmostrasExtracao)
            .WithOne(a => a.CaixaCamaraFria)
            .HasForeignKey(a => a.CaixaCamaraFriaId)
            .OnDelete(DeleteBehavior.Restrict);

        // 1–1 EtiquetaAnalise <-> AmostraExtracao
        modelBuilder.Entity<EtiquetaAnalise>()
            .HasOne(e => e.AmostraExtracao)
            .WithOne(a => a.EtiquetaAnalise)
            .HasForeignKey<EtiquetaAnalise>(e => e.AmostraExtracaoId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<EtiquetaAnalise>().HasIndex(e => e.AmostraExtracaoId).IsUnique();

        // PedidoItem: chave composta
        modelBuilder.Entity<PedidoItem>()
            .HasKey(pi => new { pi.PedidoRetiradaId, pi.AmostraId });

        modelBuilder.Entity<PedidoItem>()
            .HasOne(pi => pi.PedidoRetirada)
            .WithMany(p => p.Itens)
            .HasForeignKey(pi => pi.PedidoRetiradaId);

        modelBuilder.Entity<PedidoItem>()
            .HasOne(pi => pi.Amostra)
            .WithMany(a => a.PedidoItens)
            .HasForeignKey(pi => pi.AmostraId);

        // PedidoRetirada: duas relações com Funcionario
        modelBuilder.Entity<PedidoRetirada>()
            .HasOne(p => p.Solicitante)
            .WithMany(f => f.PedidosSolicitados)
            .HasForeignKey(p => p.SolicitanteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PedidoRetirada>()
            .HasOne(p => p.FuncionarioQueRetirou)
            .WithMany(f => f.PedidosRetirados)
            .HasForeignKey(p => p.FuncionarioQueRetirouId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
