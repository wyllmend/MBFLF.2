using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MBFLF.Data;
using MBFLF.Models;

namespace MBFLF.Pages.Solicitacoes
{
    public class PendentesModel : PageModel
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public PendentesModel(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        public IList<Solicitacao> Lista { get; set; } = new List<Solicitacao>();
        public Solicitacao? Selecionada { get; set; }
        public IList<ChatMensagem> Mensagens { get; set; } = new List<ChatMensagem>();

        [BindProperty]
        public int? IdSelecionada { get; set; }

        [BindProperty]
        public string NovaMensagem { get; set; } = string.Empty;

        public async Task OnGetAsync(int? id)
        {
            // Pega o email do usuário logado
            var usuarioEmail = User.Identity?.Name;

            Lista = await _db.Solicitacao
                .Include(s => s.Bem)
                .Where(s => s.UsuarioId == usuarioEmail && s.Status == "Pendente")
                .OrderByDescending(s => s.DataSolicitacao)
                .ToListAsync();

            IdSelecionada = id ?? Lista.FirstOrDefault()?.Id;

            if (IdSelecionada.HasValue)
            {
                Selecionada = await _db.Solicitacao
                    .Include(s => s.Bem)
                    .FirstOrDefaultAsync(s => s.Id == IdSelecionada);

                Mensagens = await _db.ChatMensagem
                    .Where(m => m.SolicitacaoId == IdSelecionada)
                    .OrderBy(m => m.DataHora)
                    .ToListAsync();
            }
        }

        public async Task<IActionResult> OnPostEnviarAsync(int solicitacaoId)
        {
            // Recupera o usuário logado via Identity
            var usuario = await _userManager.GetUserAsync(User);
            if (usuario == null) return RedirectToPage(new { id = solicitacaoId });

            _db.ChatMensagem.Add(new ChatMensagem
            {
                SolicitacaoId = solicitacaoId,
                UsuarioId = usuario.Id, // vem do IdentityUser
                Mensagem = NovaMensagem,
                DataHora = DateTime.Now
            });

            await _db.SaveChangesAsync();
            return RedirectToPage(new { id = solicitacaoId });
        }

        public async Task<IActionResult> OnPostCancelarAsync(int solicitacaoId)
        {
            var s = await _db.Solicitacao.FindAsync(solicitacaoId);
            if (s is null) return RedirectToPage();

            if (s.Status == "Pendente")
            {
                s.Status = "Cancelada";
                await _db.SaveChangesAsync();
            }
            return RedirectToPage();
        }
    }
}
