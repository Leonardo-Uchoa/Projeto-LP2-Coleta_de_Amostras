namespace API.Models.Entities;

public class PedidoRetirada
{
    public int Id { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

    public int SolicitanteId { get; set; }
    public Funcionario? Solicitante { get; set; }

    public int? FuncionarioQueRetirouId { get; set; }
    public Funcionario? FuncionarioQueRetirou { get; set; }

    public ICollection<PedidoItem> Itens { get; set; } = new List<PedidoItem>();
}
