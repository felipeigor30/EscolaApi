namespace Escola.Domain.Entities;

public class EscolaEntity
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Cnpj { get; set; }
    public string? Cidade { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

    public ICollection<Aluno> Alunos { get; set; } = new List<Aluno>();
    public ICollection<Prova> Provas { get; set; } = new List<Prova>();
}
