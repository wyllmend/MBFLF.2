using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MBFLF.Models;
using MBFLF.Data;

namespace MBFLF.Pages.Solicitacoes
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _db;

        public CreateModel(ApplicationDbContext db) => _db = db;

        [BindProperty]
        public Solicitacao Solicitacao { get; set; } = new();

        [BindProperty]
        public string NumeroPatrimonio { get; set; } = string.Empty;

        public void OnGet() { }

        public async Task<JsonResult> OnGetSuggestAsync(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return new JsonResult(Array.Empty<string>());

            var sugestoes = await _db.Bem
                .Where(b => b.NumeroPatrimonio.Contains(term))
                .OrderBy(b => b.NumeroPatrimonio)
                .Select(b => b.NumeroPatrimonio)
                .Take(10)
                .ToListAsync();

            return new JsonResult(sugestoes);
        }

        public async Task<JsonResult> OnGetGetBemAsync(string numeroPatrimonio)
        {
            var bem = await _db.Bem
                .Where(b => b.NumeroPatrimonio == numeroPatrimonio)
                .Select(b => new
                {
                    b.Id,
                    b.Nome,
                    b.MarcaModelo,
                    Origem = b.LocalizacaoAtual,
                    b.NumeroPatrimonio
                })
                .FirstOrDefaultAsync();

            if (bem is null)
                return new JsonResult(new { success = false, message = "Bem não encontrado." });

            return new JsonResult(new { success = true, bem });
        }

        public async Task<IActionResult> OnPostAsync()
        {

            //if (!ModelState.IsValid) return Page();

            var bem = await _db.Bem.FirstOrDefaultAsync(b => b.NumeroPatrimonio == NumeroPatrimonio);
            if (bem is null)
            {
                ModelState.AddModelError(nameof(NumeroPatrimonio), "Número de patrimônio não encontrado.");
                return Page();
            }

            Solicitacao.BemId = bem.Id;
            Solicitacao.Origem = bem.LocalizacaoAtual;
            Solicitacao.DataSolicitacao = DateTime.Now;
            Solicitacao.Status = "Pendente";

            if (string.IsNullOrWhiteSpace(Solicitacao.UsuarioId))
                Solicitacao.UsuarioId = "usuario@instituicao.com";

         

            _db.Solicitacao.Add(Solicitacao);
            // após salvar
            await _db.SaveChangesAsync();
            return RedirectToPage("./Pendentes", new { id = Solicitacao.Id });

        }
    }
}
