using System.Linq.Expressions;

namespace Rimas.Persistence.UoW
{
    public interface IiUpRepository<TEntity, TKey> where TEntity : class
    {
        void Delete(IEnumerable<TEntity> entitiesToDelete);
        void Delete(TEntity entityToDelete);
        void Delete(TKey id);
        //void Dispose();
        IQueryable<TEntity> Get();
        IQueryable<TEntity> Get(Expression<Func<TEntity, bool>> filter, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy, params Expression<Func<TEntity, object>>[] includeProperties);
        IQueryable<TEntity> Get(params Expression<Func<TEntity, object>>[] includeProperties);
        Task<TEntity> GetById(TKey id);
        Task<TEntity> GetById(TKey id, params Expression<Func<TEntity, object>>[] includeProperties);
        void Insert(TEntity entity);
        void Save();
        Task SaveAsync();
        void Update(IEnumerable<TEntity> entitiesToUpdate);
        void Update(TEntity entityToUpdate);
    }
}