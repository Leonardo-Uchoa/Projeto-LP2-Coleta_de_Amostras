namespace API.Models.Entities;

public abstract class Amostra
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Lote { get; set; } = string.Empty;
    public DateTime Validade { get; set; }
    public int TamanhoEmMl { get; set; }

    public int FuncionarioQueGuardouId { get; set; }
    public Funcionario FuncionarioQueGuardou { get; set; } = null!;
}
