
namespace Rimas.Persistence.UoW
{
    public interface IiUpUnitOfWork
    {
        void BeginTransaction();
        void Commit();
        //void Dispose();
        iUpRepository<TEntity, TKey> Repository<TEntity, TKey>() where TEntity : class;
        void Rollback();
        void Save();
        Task SaveAsync();
    }
}