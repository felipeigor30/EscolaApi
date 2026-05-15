using Escola.Application.Interfaces;
using Escola.Domain.Entities;
using Escola.Infrastructure.Data;
using Escola.Infrastructure.Repositories;

namespace Escola.Infrastructure.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly EscolaDbContext _context;

    public UnitOfWork(EscolaDbContext context)
    {
        _context = context;
        Escolas = new Repository<EscolaEntity>(_context);
        Alunos = new Repository<Aluno>(_context);
        Provas = new Repository<Prova>(_context);
        Notas = new Repository<Nota>(_context);
        Presencas = new Repository<Presenca>(_context);
    }

    public IRepository<EscolaEntity> Escolas { get; }
    public IRepository<Aluno> Alunos { get; }
    public IRepository<Prova> Provas { get; }
    public IRepository<Nota> Notas { get; }
    public IRepository<Presenca> Presencas { get; }

    public async Task<int> CommitAsync() =>
        await _context.SaveChangesAsync();
}
