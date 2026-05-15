using Escola.Domain.Entities;

namespace Escola.Application.Interfaces;

public interface IUnitOfWork
{
    IRepository<EscolaEntity> Escolas { get; }
    IRepository<Aluno> Alunos { get; }
    IRepository<Prova> Provas { get; }
    IRepository<Nota> Notas { get; }
    IRepository<Presenca> Presencas { get; }

    Task<int> CommitAsync();
}
