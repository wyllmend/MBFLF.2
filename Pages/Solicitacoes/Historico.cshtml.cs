using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MBFLF.Data;
using MBFLF.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MBFLF.Pages.Solicitacoes
{
    public class HistoricoModel : PageModel
    {
        private readonly ApplicationDbContext _db;
        public HistoricoModel(ApplicationDbContext db) => _db = db;

        public IList<Solicitacao> Itens { get; set; } = new List<Solicitacao>();

        public async Task OnGetAsync()
        {
            var usuario = User.Identity?.Name ?? "usuario@instituicao.com";
            Itens = await _db.Solicitacao
                .Include(s => s.Bem)
                .Where(s => s.UsuarioId == usuario && s.Status != "Pendente")
                .OrderByDescending(s => s.DataSolicitacao)
                .ToListAsync();
        }
    }
}
