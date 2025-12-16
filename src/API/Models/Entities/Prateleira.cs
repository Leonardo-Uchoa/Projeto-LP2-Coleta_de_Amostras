namespace API.Models.Entities;

public class Prateleira
{
    public int Id { get; set; }
    public int Numero { get; set; }

    public int SalaContraProvaId { get; set; }
    public SalaContraProva? SalaContraProva { get; set; }

    public ICollection<CaixaContraProva> Caixas { get; set; } = new List<CaixaContraProva>();
    public ICollection<AmostraEnvase> AmostrasEnvase { get; set; } = new List<AmostraEnvase>();
}
