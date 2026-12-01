using Microsoft.EntityFrameworkCore;
using PresencaJiuJitsu.Modelos;

namespace PresencaJiuJitsu.Dados;

public class ContextoPresenca(DbContextOptions<ContextoPresenca> opcoes) : DbContext(opcoes)
{
    public DbSet<Turma> Turmas => Set<Turma>();
    public DbSet<Aluno> Alunos => Set<Aluno>();
    public DbSet<Chamada> Chamadas => Set<Chamada>();
    public DbSet<Presenca> Presencas => Set<Presenca>();

    protected override void OnModelCreating(ModelBuilder modelo)
    {
        modelo.Entity<Chamada>().HasIndex(chamada => new { chamada.TurmaId, chamada.Data }).IsUnique();
        modelo.Entity<Presenca>().HasKey(presenca => new { presenca.ChamadaId, presenca.AlunoId });
    }
}
