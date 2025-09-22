using Microsoft.EntityFrameworkCore;
using MiniKanban.Business.Interfaces.Repositories;
using MiniKanban.Business.Models;
using MiniKanban.Data.Context;
using System.Linq.Expressions;

namespace MiniKanban.Data.Repositories
{
    public abstract class BaseRepository<T> : IRepository<T> where T : Entity, new()
    {
        protected readonly AppDbContext _context;
        protected readonly DbSet<T> _dbSet;

        protected BaseRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public virtual async Task Adicionar(T entity)
        {
            await _context.AddAsync(entity);
            await SaveChanges();
        }

        public virtual async Task<T?> ObterPorId(Guid id)
        {
            return await _dbSet.FindAsync(id);
        }

        public virtual async Task<List<T>> ObterTodos()
        {
            return await _dbSet.ToListAsync();
        }

        public virtual async Task Atualizar(T entity)
        {
            _dbSet.Update(entity);
            await SaveChanges();
        }

        public virtual async Task Remover(Guid id)
        {
            var model = await ObterPorId(id);

            if (model == null)
                return;

            _dbSet.Remove(model);
            await SaveChanges();
        }

        public async Task<IEnumerable<T>> Buscar(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.AsNoTracking().Where(predicate).ToListAsync();
        }

        public async Task<int> SaveChanges()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
