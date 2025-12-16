namespace API.Models.DTOs;

public record PedidoItemCreateDto(int AmostraId, int Quantidade);
public record PedidoCreateDto(int SolicitanteId, List<PedidoItemCreateDto> Itens);
