namespace API.Models.DTOs;

public record AmostraEnvaseCreateDto(
    string Nome,
    string Lote,
    DateTime Validade,
    int Quantidade,
    int FuncionarioQueGuardouId,
    int PrateleiraId,
    int? CaixaContraProvaId
);

public record AmostraExtracaoCreateDto(
    string Nome,
    string Lote,
    DateTime Validade,
    int Quantidade,
    int FuncionarioQueGuardouId,
    int CaixaCamaraFriaId
);

public record AmostraReadDto(
    int Id,
    string Tipo,
    string Nome,
    string Lote,
    DateTime Validade,
    int Quantidade,
    int FuncionarioQueGuardouId
);
