using System.ComponentModel.DataAnnotations;
using API.Models.Enums;

namespace API.Models.Entities;

public class Funcionario
{
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public string Nome { get; set; } = default!;

    [Required, MaxLength(50)]
    public string Matricula { get; set; } = default!;

    [Required, MaxLength(120)]
    public string Email { get; set; } = default!;

    public CargoFuncionario Cargo { get; set; }

    public ICollection<Amostra> AmostrasGuardadas { get; set; } = new List<Amostra>();
    public ICollection<PedidoRetirada> PedidosSolicitados { get; set; } = new List<PedidoRetirada>();
    public ICollection<PedidoRetirada> PedidosRetirados { get; set; } = new List<PedidoRetirada>();
}
