using API.Models.Enums;

namespace API.Models.Entities;

public class Pedido
{
    public int Id { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

    public int SolicitanteId { get; set; }
    public Funcionario Solicitante { get; set; } = null!;

    public int FuncionarioQueVaiRetirarId { get; set; }
    public Funcionario FuncionarioQueVaiRetirar { get; set; } = null!;

    public string LoteAmostra { get; set; } = string.Empty;
    public OrigemPedido Origem { get; set; }

    // prateleira (suco) OU caixa (extração)
    public int LocalNumero { get; set; }

    public int Quantidade { get; set; }
}
