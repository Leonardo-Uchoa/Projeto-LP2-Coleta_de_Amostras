namespace API.Models.Entities;

public class PedidoItem
{
    public int PedidoRetiradaId { get; set; }
    public PedidoRetirada? PedidoRetirada { get; set; }

    public int AmostraId { get; set; }
    public Amostra? Amostra { get; set; }

    public int Quantidade { get; set; }
}
