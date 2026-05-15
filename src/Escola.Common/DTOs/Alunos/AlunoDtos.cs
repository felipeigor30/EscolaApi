namespace Escola.Common.DTOs.Alunos;

public record CriarAlunoDto(int EscolaId, string Nome, string? Email, DateTime DataNascimento);
public record AtualizarAlunoDto(string Nome, string? Email, DateTime DataNascimento);
public record AlunoDto(int Id, int EscolaId, string Nome, string? Email, DateTime DataNascimento);
