using Escola.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Escola.Infrastructure.Data;

public class EscolaDbContext : DbContext
{
    public EscolaDbContext(DbContextOptions<EscolaDbContext> options) : base(options)
    {
    }

    public DbSet<EscolaEntity> Escolas => Set<EscolaEntity>();
    public DbSet<Aluno> Alunos => Set<Aluno>();
    public DbSet<Prova> Provas => Set<Prova>();
    public DbSet<Nota> Notas => Set<Nota>();
    public DbSet<Presenca> Presencas => Set<Presenca>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EscolaEntity>(entity =>
        {
            entity.ToTable("Escolas");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Nome).HasMaxLength(150).IsRequired();
            entity.Property(x => x.Cnpj).HasMaxLength(20);
            entity.Property(x => x.Cidade).HasMaxLength(100);
        });

        modelBuilder.Entity<Aluno>(entity =>
        {
            entity.ToTable("Alunos");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Nome).HasMaxLength(150).IsRequired();
            entity.Property(x => x.Email).HasMaxLength(150);
            entity.HasOne(x => x.Escola)
                .WithMany(x => x.Alunos)
                .HasForeignKey(x => x.EscolaId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Prova>(entity =>
        {
            entity.ToTable("Provas");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Titulo).HasMaxLength(150).IsRequired();
            entity.Property(x => x.Disciplina).HasMaxLength(100).IsRequired();
            entity.Property(x => x.ValorTotal).HasConversion<double>();
            entity.HasOne(x => x.Escola)
                .WithMany(x => x.Provas)
                .HasForeignKey(x => x.EscolaId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Nota>(entity =>
        {
            entity.ToTable("Notas");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ValorObtido).HasConversion<double>();
            entity.Property(x => x.Observacao).HasMaxLength(300);
            entity.HasIndex(x => new { x.AlunoId, x.ProvaId }).IsUnique();
            entity.HasOne(x => x.Aluno)
                .WithMany(x => x.Notas)
                .HasForeignKey(x => x.AlunoId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Prova)
                .WithMany(x => x.Notas)
                .HasForeignKey(x => x.ProvaId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Presenca>(entity =>
        {
            entity.ToTable("Presencas");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Observacao).HasMaxLength(300);
            entity.HasIndex(x => new { x.AlunoId, x.DataAula }).IsUnique();
            entity.HasOne(x => x.Aluno)
                .WithMany(x => x.Presencas)
                .HasForeignKey(x => x.AlunoId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
