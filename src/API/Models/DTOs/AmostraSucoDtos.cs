namespace API.Models.DTOs;

public record AmostraSucoCreateDto(
    string Nome,
    string Lote,
    DateTime Validade,
    int TamanhoEmMl,
    int PrateleiraContraProvaNumero,
    int FuncionarioQueGuardouId
);

public record AmostraSucoUpdateDto(
    string Nome,
    string Lote,
    DateTime Validade,
    int TamanhoEmMl,
    int PrateleiraContraProvaNumero,
    int FuncionarioQueGuardouId
);

public record AmostraSucoReadDto(
    int Id,
    string Nome,
    string Lote,
    DateTime Validade,
    int TamanhoEmMl,
    int PrateleiraContraProvaNumero,
    int FuncionarioQueGuardouId
);
