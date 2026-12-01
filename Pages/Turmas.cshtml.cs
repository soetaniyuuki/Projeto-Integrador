using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PresencaJiuJitsu.Dados;
using PresencaJiuJitsu.Modelos;

namespace PresencaJiuJitsu.Pages;

public class TurmasModel(ContextoPresenca banco) : PageModel
{
    [BindProperty]
    [Required(ErrorMessage = "Informe o nome da turma.")]
    [StringLength(100, ErrorMessage = "Use até 100 caracteres.")]
    public string? Nome { get; set; }

    public List<Turma> Turmas { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Turmas = await banco.Turmas.OrderBy(turma => turma.Nome).ToListAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await OnGetAsync();
            return Page();
        }

        banco.Turmas.Add(new Turma { Nome = Nome!.Trim() });
        await banco.SaveChangesAsync();
        TempData["Mensagem"] = "Turma cadastrada.";
        return RedirectToPage();
    }
}
