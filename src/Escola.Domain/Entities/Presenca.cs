namespace Escola.Domain.Entities;

public class Presenca
{
    public int Id { get; set; }
    public int AlunoId { get; set; }
    public DateTime DataAula { get; set; }
    public bool Presente { get; set; }
    public string? Observacao { get; set; }

    public Aluno Aluno { get; set; } = null!;
}
