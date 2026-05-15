using System.Linq.Expressions;

namespace Escola.Application.Interfaces;

public interface IRepository<T> where T : class
{
    Task<T?> ObterPorIdAsync(int id);
    Task<List<T>> ListarAsync();
    Task<List<T>> BuscarAsync(Expression<Func<T, bool>> predicate);
    Task AdicionarAsync(T entity);
    void Atualizar(T entity);
    void Remover(T entity);
}
