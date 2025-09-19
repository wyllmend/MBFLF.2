namespace MBFLF.Models;

public class ChatMensagem
{
    public int Id { get; set; }

    public int SolicitacaoId { get; set; }
    public Solicitacao Solicitacao { get; set; } = null!;

    public string UsuarioId { get; set; }
    public ApplicationUser Usuario { get; set; } = null!;

    public string Mensagem { get; set; } = string.Empty;
    public DateTime DataHora { get; set; } = DateTime.Now;
}
