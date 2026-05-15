namespace Escola.Common.DTOs.Provas;

public record CriarProvaDto(int EscolaId, string Titulo, string Disciplina, DateTime DataProva, decimal ValorTotal);
public record ProvaDto(int Id, int EscolaId, string Titulo, string Disciplina, DateTime DataProva, decimal ValorTotal);
