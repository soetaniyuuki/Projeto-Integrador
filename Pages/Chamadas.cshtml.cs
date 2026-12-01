using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PresencaJiuJitsu.Dados;
using PresencaJiuJitsu.Modelos;

namespace PresencaJiuJitsu.Pages;

public class ChamadasModel(ContextoPresenca banco) : PageModel
{
    [BindProperty(SupportsGet = true)]
    [Required(ErrorMessage = "Selecione a turma.")]
    [Display(Name = "Turma")]
    public int? TurmaId { get; set; }

    [BindProperty(SupportsGet = true)]
    [Required(ErrorMessage = "Informe a data da aula.")]
    [Display(Name = "Data da aula")]
    public DateOnly? Data { get; set; }

    [BindProperty]
    public List<int> AlunosPresentes { get; set; } = [];

    public List<SelectListItem> Turmas { get; private set; } = [];
    public List<Chamada> Historico { get; private set; } = [];
    public List<Aluno> Alunos { get; private set; } = [];
    public Chamada? ChamadaAberta { get; private set; }
    public string? NomeTurma { get; private set; }
    public bool ChamadaCarregada { get; private set; }

    public async Task OnGetAsync()
    {
        if (Request.Query.Count > 0)
        {
            await ValidarTurmaAsync();
            if (ModelState.IsValid)
            {
                await CarregarChamadaAsync();
                AlunosPresentes = ChamadaAberta?.Presencas.Where(presenca => presenca.Presente)
                    .Select(presenca => presenca.AlunoId).ToList() ?? [];
            }
        }
        else
        {
            ModelState.Clear();
        }

        await CarregarListasAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await ValidarTurmaAsync();

        if (!ModelState.IsValid)
        {
            await CarregarListasAsync();
            return Page();
        }

        await using var transacao = await banco.Database.BeginTransactionAsync();
        await CarregarChamadaAsync();

        var idsDaTurma = Alunos.Select(aluno => aluno.Id).ToHashSet();
        var idsPresentes = AlunosPresentes.ToHashSet();
        if (!idsPresentes.IsSubsetOf(idsDaTurma))
            ModelState.AddModelError("", "A chamada contém alunos de outra turma ou alunos inexistentes.");
        if (Alunos.Count == 0)
            ModelState.AddModelError("", "Cadastre alunos nesta turma antes de salvar a chamada.");

        if (!ModelState.IsValid)
        {
            await CarregarListasAsync();
            return Page();
        }

        var chamada = ChamadaAberta;
        if (chamada is null)
        {
            chamada = new Chamada { TurmaId = TurmaId!.Value, Data = Data!.Value };
            banco.Chamadas.Add(chamada);
        }

        var registros = chamada.Presencas.ToDictionary(presenca => presenca.AlunoId);
        foreach (var aluno in Alunos)
        {
            var presente = idsPresentes.Contains(aluno.Id);
            if (registros.TryGetValue(aluno.Id, out var registro))
                registro.Presente = presente;
            else
                chamada.Presencas.Add(new Presenca { AlunoId = aluno.Id, Presente = presente });
        }

        await banco.SaveChangesAsync();
        await transacao.CommitAsync();
        TempData["Mensagem"] = "Chamada salva.";
        return RedirectToPage(new { TurmaId, Data = Data!.Value.ToString("yyyy-MM-dd") });
    }

    private async Task ValidarTurmaAsync()
    {
        if (!TurmaId.HasValue)
            return;

        NomeTurma = await banco.Turmas.Where(turma => turma.Id == TurmaId)
            .Select(turma => turma.Nome).SingleOrDefaultAsync();
        if (NomeTurma is null)
            ModelState.AddModelError(nameof(TurmaId), "Selecione uma turma cadastrada.");
    }

    private async Task CarregarChamadaAsync()
    {
        Alunos = await banco.Alunos.Where(aluno => aluno.TurmaId == TurmaId)
            .OrderBy(aluno => aluno.Nome).ThenBy(aluno => aluno.Id).ToListAsync();
        ChamadaAberta = await banco.Chamadas.Include(chamada => chamada.Presencas)
            .SingleOrDefaultAsync(chamada => chamada.TurmaId == TurmaId && chamada.Data == Data);
        ChamadaCarregada = true;
    }

    private async Task CarregarListasAsync()
    {
        Turmas = await banco.Turmas.OrderBy(turma => turma.Nome)
            .Select(turma => new SelectListItem(turma.Nome, turma.Id.ToString())).ToListAsync();
        Historico = await banco.Chamadas.AsNoTracking().Include(chamada => chamada.Turma)
            .Include(chamada => chamada.Presencas)
            .OrderByDescending(chamada => chamada.Data).ThenBy(chamada => chamada.Turma.Nome)
            .ToListAsync();
    }
}
