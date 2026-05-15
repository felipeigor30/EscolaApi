namespace Escola.Domain.Entities;

public class Nota
{
    public int Id { get; set; }
    public int AlunoId { get; set; }
    public int ProvaId { get; set; }
    public decimal ValorObtido { get; set; }
    public string? Observacao { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

    public Aluno Aluno { get; set; } = null!;
    public Prova Prova { get; set; } = null!;
}
