using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MBFLF.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<MBFLF.Models.Bem> Bem { get; set; } = default!;
        public DbSet<MBFLF.Models.Solicitacao> Solicitacao { get; set; } = default!;
        public DbSet<MBFLF.Models.ChatMensagem> ChatMensagem { get; set; } = default!;

    }
}
