namespace API.Models.Entities;

public class AmostraEnvase : Amostra
{
    // Mantido conforme PUML (pode ser redundante; validação pode ser feita na camada de serviço).
    public int PrateleiraId { get; set; }
    public Prateleira? Prateleira { get; set; }

    public int? CaixaContraProvaId { get; set; }
    public CaixaContraProva? CaixaContraProva { get; set; }
}
