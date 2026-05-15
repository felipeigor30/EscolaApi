namespace Escola.Common.DTOs.Presencas;

public record RegistrarPresencaDto(int AlunoId, DateTime DataAula, bool Presente, string? Observacao);
public record PresencaDto(int Id, int AlunoId, string NomeAluno, DateTime DataAula, bool Presente, string? Observacao);
