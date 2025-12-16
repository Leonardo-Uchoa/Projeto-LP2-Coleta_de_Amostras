using API.Models.Enums;

namespace API.Models.DTOs;

public record FuncionarioCreateDto(string Nome, string Matricula, string Email, CargoFuncionario Cargo);
public record FuncionarioUpdateDto(string Nome, string Matricula, string Email, CargoFuncionario Cargo);
public record FuncionarioReadDto(int Id, string Nome, string Matricula, string Email, CargoFuncionario Cargo);
