using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Collections;

using Rimas.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace Rimas.Persistence.UoW
{
    public class iUpRepository<TEntity, TKey> : IiUpRepository<TEntity, TKey> where TEntity : class
    {
        iUpContext context;
        DbSet<TEntity> dbSet;

        public iUpRepository(iUpContext context)
        {
            this.context = context;
            dbSet = this.context.Set<TEntity>();
        }

        public virtual IQueryable<TEntity> Get()
        {
            var query = dbSet.AsQueryable();

            return query;
        }

        public virtual IQueryable<TEntity> Get(
            Expression<Func<TEntity, bool>> filter,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy,
            params Expression<Func<TEntity, object>>[] includeProperties)
        {
            var query = dbSet.AsQueryable();

            if (filter != null)
            {
                query = query.Where(filter);
            }

            if (includeProperties != null)
            {
                foreach (var includeProperty in includeProperties)
                {
                    query = query.Include(includeProperty);
                }
            }

            if (orderBy != null)
            {
                return orderBy(query);
            }
            else
            {
                return query;
            }
        }

        public virtual IQueryable<TEntity> Get(
            params Expression<Func<TEntity, object>>[] includeProperties
            )
        {
            var query = dbSet.AsQueryable();

            if (includeProperties != null)
            {
                foreach (var includeProperty in includeProperties)
                {
                    query = query.Include(includeProperty);
                }
            }

            return query;
        }

        public async virtual Task<TEntity> GetById(TKey id)
        {
            return await dbSet.FindAsync(id);
        }

        public async virtual Task<TEntity> GetById(
            TKey id,
            params Expression<Func<TEntity, object>>[] includeProperties
            )
        {
            var query = dbSet.AsQueryable();

            if (includeProperties != null)
            {
                foreach (var includeProperty in includeProperties)
                {
                    query = query.Include(includeProperty);
                }
            }

            return await GetById(id);
        }

        public virtual void Insert(TEntity entity)
        {
            dbSet.Add(entity);
        }

        public virtual void Delete(TKey id)
        {
            TEntity entityToDelete = dbSet.Find(id);
            Delete(entityToDelete);
        }

        public virtual void Delete(TEntity entityToDelete)
        {
            if (context.Entry(entityToDelete).State == EntityState.Detached)
            {
                dbSet.Attach(entityToDelete);
            }

            context.Entry<TEntity>(entityToDelete).State = EntityState.Deleted;

        }

        public virtual void Delete(IEnumerable<TEntity> entitiesToDelete)
        {
            foreach (var entityToDelete in entitiesToDelete)
            {
                Delete(entityToDelete);
            }
        }

        public virtual void Update(TEntity entityToUpdate)
        {
            if (context.Entry(entityToUpdate).State == EntityState.Detached)
            {
                dbSet.Attach(entityToUpdate);
            }

            context.Entry(entityToUpdate).State = EntityState.Modified;
        }

        public virtual void Update(IEnumerable<TEntity> entitiesToUpdate)
        {
            foreach (var entityToUpdate in entitiesToUpdate)
            {
                Update(entityToUpdate);
            }
        }

        public void Save()
        {
            context.SaveChanges();
        }

        public async Task SaveAsync()
        {
            context.SaveChangesAsync();
        }

        //private bool disposed = false;

        ////public DbSet<TEntity> DbSet { get => dbSet; set => dbSet = value; }

        //protected virtual void Dispose(bool disposing)
        //{
        //    if (!this.disposed)
        //    {
        //        if (disposing)
        //        {
        //            context.Dispose();
        //        }
        //    }
        //    this.disposed = true;
        //}

        //public void Dispose()
        //{
        //    Dispose(true);
        //    GC.SuppressFinalize(this);
        //}

    }
}
