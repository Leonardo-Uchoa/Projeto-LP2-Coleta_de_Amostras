using API.Models.Enums;

namespace API.Models.Entities;

public class SalaContraProva
{
    public int Id { get; set; }
    public TipoSalaContraProva Tipo { get; set; }

    public ICollection<Prateleira> Prateleiras { get; set; } = new List<Prateleira>();
}
