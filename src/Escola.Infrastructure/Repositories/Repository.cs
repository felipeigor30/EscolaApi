using System.Linq.Expressions;
using Escola.Application.Interfaces;
using Escola.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Escola.Infrastructure.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    private readonly EscolaDbContext _context;
    private readonly DbSet<T> _dbSet;

    public Repository(EscolaDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public async Task<T?> ObterPorIdAsync(int id) =>
        await _dbSet.FindAsync(id);

    public async Task<List<T>> ListarAsync() =>
        await _dbSet.AsNoTracking().ToListAsync();

    public async Task<List<T>> BuscarAsync(Expression<Func<T, bool>> predicate) =>
        await _dbSet.Where(predicate).ToListAsync();

    public async Task AdicionarAsync(T entity) =>
        await _dbSet.AddAsync(entity);

    public void Atualizar(T entity) =>
        _dbSet.Update(entity);

    public void Remover(T entity) =>
        _dbSet.Remove(entity);
}
