using System.ComponentModel.DataAnnotations;

namespace API.Models.Entities;

public class CaixaCamaraFria
{
    public int Id { get; set; }

    [Required, MaxLength(60)]
    public string Codigo { get; set; } = default!;

    public int CamaraFriaId { get; set; }
    public CamaraFria? CamaraFria { get; set; }

    public ICollection<AmostraExtracao> AmostrasExtracao { get; set; } = new List<AmostraExtracao>();
}
