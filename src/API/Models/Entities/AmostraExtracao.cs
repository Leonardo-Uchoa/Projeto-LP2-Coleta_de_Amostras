namespace API.Models.Entities;

public class AmostraExtracao : Amostra
{
    public int CaixaCamaraFriaId { get; set; }
    public CaixaCamaraFria? CaixaCamaraFria { get; set; }

    public EtiquetaAnalise? EtiquetaAnalise { get; set; }
}
