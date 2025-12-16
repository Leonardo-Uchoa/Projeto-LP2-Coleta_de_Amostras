using System.ComponentModel.DataAnnotations;

namespace API.Models.Entities;

public class CamaraFria
{
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public string Nome { get; set; } = default!;

    public ICollection<CaixaCamaraFria> Caixas { get; set; } = new List<CaixaCamaraFria>();
}
