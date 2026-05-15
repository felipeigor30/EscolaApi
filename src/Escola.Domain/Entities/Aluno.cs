namespace Escola.Domain.Entities;

public class Aluno
{
    public int Id { get; set; }
    public int EscolaId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Email { get; set; }
    public DateTime DataNascimento { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

    public EscolaEntity Escola { get; set; } = null!;
    public ICollection<Nota> Notas { get; set; } = new List<Nota>();
    public ICollection<Presenca> Presencas { get; set; } = new List<Presenca>();
}
