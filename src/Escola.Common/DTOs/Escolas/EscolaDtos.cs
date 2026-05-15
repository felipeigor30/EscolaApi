namespace Escola.Common.DTOs.Escolas;

public record CriarEscolaDto(string Nome, string? Cnpj, string? Cidade);
public record EscolaDto(int Id, string Nome, string? Cnpj, string? Cidade);
