namespace Escola.Domain.Entities;

public class Prova
{
    public int Id { get; set; }
    public int EscolaId { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Disciplina { get; set; } = string.Empty;
    public DateTime DataProva { get; set; }
    public decimal ValorTotal { get; set; }

    public EscolaEntity Escola { get; set; } = null!;
    public ICollection<Nota> Notas { get; set; } = new List<Nota>();
}
