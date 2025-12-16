using System.ComponentModel.DataAnnotations;

namespace API.Models.Entities;

public class CaixaContraProva
{
    public int Id { get; set; }

    [Required, MaxLength(60)]
    public string Codigo { get; set; } = default!;

    public int PrateleiraId { get; set; }
    public Prateleira? Prateleira { get; set; }

    public ICollection<AmostraEnvase> AmostrasEnvase { get; set; } = new List<AmostraEnvase>();
}
