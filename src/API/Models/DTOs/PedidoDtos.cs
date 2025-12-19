using API.Models.Enums;

namespace API.Models.DTOs;

public record PedidoCreateDto(
    int SolicitanteId,
    int FuncionarioQueVaiRetirarId,
    string LoteAmostra,
    OrigemPedido Origem,
    int LocalNumero,
    int Quantidade
);

public record PedidoUpdateDto(
    int SolicitanteId,
    int FuncionarioQueVaiRetirarId,
    string LoteAmostra,
    OrigemPedido Origem,
    int LocalNumero,
    int Quantidade
);

public record PedidoReadDto(
    int Id,
    DateTime CriadoEm,
    int SolicitanteId,
    int FuncionarioQueVaiRetirarId,
    string LoteAmostra,
    OrigemPedido Origem,
    int LocalNumero,
    int Quantidade
);
