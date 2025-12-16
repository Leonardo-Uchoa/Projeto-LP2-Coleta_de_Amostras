using System.ComponentModel.DataAnnotations;

namespace API.Models.Entities;

public class Amostra
{
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public string Nome { get; set; } = default!;

    [Required, MaxLength(60)]
    public string Lote { get; set; } = default!;

    public DateTime Validade { get; set; }

    public int Quantidade { get; set; }

    public int FuncionarioQueGuardouId { get; set; }
    public Funcionario? FuncionarioQueGuardou { get; set; }

    public ICollection<PedidoItem> PedidoItens { get; set; } = new List<PedidoItem>();
}
