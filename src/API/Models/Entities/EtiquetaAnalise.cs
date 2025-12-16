using System.ComponentModel.DataAnnotations;

namespace API.Models.Entities;

public class EtiquetaAnalise
{
    public int Id { get; set; }

    [Range(0, 1000)]
    public decimal Brix { get; set; }

    [Range(0, 1000)]
    public decimal Ratio { get; set; }

    [Range(0, 14)]
    public decimal Ph { get; set; }

    [Range(0, 1000)]
    public decimal Acidez { get; set; }

    public int AmostraExtracaoId { get; set; }
    public AmostraExtracao? AmostraExtracao { get; set; }
}
