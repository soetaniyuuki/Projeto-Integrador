using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using PresencaJiuJitsu.Dados;
using PresencaJiuJitsu.Modelos;

var demonstracao = args.Contains("--demonstracao");
var builder = WebApplication.CreateBuilder(args.Where(arg => arg != "--demonstracao").ToArray());
var pasta = Path.Combine(builder.Environment.ContentRootPath, "DadosLocais");
Directory.CreateDirectory(pasta);
var arquivo = Path.Combine(pasta, demonstracao ? "demonstracao.db" : "presenca.db");
var conexao = new SqliteConnectionStringBuilder { DataSource = arquivo, ForeignKeys = true };

builder.Services.AddRazorPages().AddMvcOptions(opcoes =>
{
    opcoes.ModelBindingMessageProvider.SetAttemptedValueIsInvalidAccessor(
        (_, campo) => $"Informe um valor válido para {campo}.");
    opcoes.ModelBindingMessageProvider.SetNonPropertyAttemptedValueIsInvalidAccessor(
        _ => "Informe um valor válido.");
});
builder.Services.AddDbContext<ContextoPresenca>(opcoes => opcoes.UseSqlite(conexao.ToString()));

var app = builder.Build();
app.UseRequestLocalization("pt-BR");
app.UseStaticFiles();
app.MapRazorPages();

using (var escopo = app.Services.CreateScope())
{
    var banco = escopo.ServiceProvider.GetRequiredService<ContextoPresenca>();
    await banco.Database.EnsureCreatedAsync();

    if (demonstracao && !await banco.Turmas.AnyAsync())
    {
        var iniciante = new Turma { Nome = "Iniciantes — segunda e quarta" };
        var avancado = new Turma { Nome = "Avançados — terça e quinta" };
        var lia = new Aluno { Nome = "Lia Monteiro", Turma = iniciante };
        var rui = new Aluno { Nome = "Rui Barreto", Turma = iniciante };
        var chamada = new Chamada { Turma = iniciante, Data = new DateOnly(2026, 11, 25) };
        banco.AddRange(
            new Presenca { Chamada = chamada, Aluno = lia, Presente = true },
            new Presenca { Chamada = chamada, Aluno = rui, Presente = false },
            new Aluno { Nome = "Nina Duarte", Turma = avancado });
        await banco.SaveChangesAsync();
    }
}

await app.RunAsync();
