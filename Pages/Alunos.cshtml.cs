using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PresencaJiuJitsu.Dados;
using PresencaJiuJitsu.Modelos;

namespace PresencaJiuJitsu.Pages;

public class AlunosModel(ContextoPresenca banco) : PageModel
{
    [BindProperty]
    [Required(ErrorMessage = "Informe o nome do aluno.")]
    [StringLength(100, ErrorMessage = "Use até 100 caracteres.")]
    public string? Nome { get; set; }

    [BindProperty]
    [Required(ErrorMessage = "Selecione a turma do aluno.")]
    [Display(Name = "Turma")]
    public int? TurmaId { get; set; }

    public List<Aluno> Alunos { get; private set; } = [];
    public List<SelectListItem> Turmas { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Alunos = await banco.Alunos.Include(aluno => aluno.Turma)
            .OrderBy(aluno => aluno.Nome).ToListAsync();
        Turmas = await banco.Turmas.OrderBy(turma => turma.Nome)
            .Select(turma => new SelectListItem(turma.Nome, turma.Id.ToString())).ToListAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (TurmaId.HasValue && !await banco.Turmas.AnyAsync(turma => turma.Id == TurmaId))
            ModelState.AddModelError(nameof(TurmaId), "Selecione uma turma cadastrada.");

        if (!ModelState.IsValid)
        {
            await OnGetAsync();
            return Page();
        }

        banco.Alunos.Add(new Aluno { Nome = Nome!.Trim(), TurmaId = TurmaId!.Value });
        await banco.SaveChangesAsync();
        TempData["Mensagem"] = "Aluno cadastrado.";
        return RedirectToPage();
    }
}
