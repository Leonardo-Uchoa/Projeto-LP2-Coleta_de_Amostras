namespace API.Models.DTOs;

public record AmostraExtracaoCreateDto(
    string Nome,
    string Lote,
    DateTime Validade,
    int TamanhoEmMl,
    int CaixaCamaraFriaNumero,
    int FuncionarioQueGuardouId
);

public record AmostraExtracaoUpdateDto(
    string Nome,
    string Lote,
    DateTime Validade,
    int TamanhoEmMl,
    int CaixaCamaraFriaNumero,
    int FuncionarioQueGuardouId
);

public record AmostraExtracaoReadDto(
    int Id,
    string Nome,
    string Lote,
    DateTime Validade,
    int TamanhoEmMl,
    int CaixaCamaraFriaNumero,
    int FuncionarioQueGuardouId
);
