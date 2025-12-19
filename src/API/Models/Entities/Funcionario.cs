using API.Models.Enums;

namespace API.Models.Entities;

public class Funcionario
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Matricula { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public CargoFuncionario Cargo { get; set; }
}
