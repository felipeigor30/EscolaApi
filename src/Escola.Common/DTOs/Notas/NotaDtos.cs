namespace Escola.Common.DTOs.Notas;

public record LancarNotaDto(int AlunoId, int ProvaId, decimal ValorObtido, string? Observacao);
public record NotaDto(int Id, int AlunoId, int ProvaId, string NomeAluno, string TituloProva, string Disciplina, decimal ValorObtido, decimal ValorTotal);
