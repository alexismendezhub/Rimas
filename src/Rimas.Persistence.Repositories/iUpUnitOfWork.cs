using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Collections;

using Rimas.Persistence.Data;
using Microsoft.EntityFrameworkCore.Storage;

namespace Rimas.Persistence.UoW
{
    public class iUpUnitOfWork : IiUpUnitOfWork
    {

        iUpContext _context;
        IDbContextTransaction _transaction;
        Hashtable _repositories;
        
        public iUpUnitOfWork(iUpContext context)
        {
            _context = context;
        }

        public void BeginTransaction()
        {
            _transaction = _context.Database.BeginTransaction();
        }

        public void Commit()
        {
            _transaction.Commit();
        }

        public void Rollback()
        {
            _transaction.Rollback();
        }

        public iUpRepository<TEntity, TKey> Repository<TEntity, TKey>() where TEntity : class
        {
            iUpRepository<TEntity, TKey> repository = new iUpRepository<TEntity, TKey>(_context);

            if (_repositories == null)
            {
                _repositories = new Hashtable();
            }

            if (!_repositories.ContainsKey(repository.GetType()))
            {
                _repositories.Add(repository.GetType(), repository);
            }
            else
            {
                repository = (iUpRepository<TEntity, TKey>)_repositories[repository.GetType()];
            }

            return repository;
        }

        public void Save()
        {
            try
            {
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                string err = ex.Message;
                throw;
            }
        }

        public async Task SaveAsync()
        {
            try
            {
                _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                string err = ex.Message;
                throw;
            }
        }

        //private bool _disposed = false;

        //protected virtual void Dispose(bool disposing)
        //{
        //    if (!this._disposed)
        //    {
        //        if (disposing)
        //        {
        //            if (_transaction != null)
        //            {
        //                _transaction.Dispose();
        //                _transaction = null;
        //            }
        //            _context.Dispose();
        //            _repositories = null;
        //        }
        //    }
        //    this._disposed = true;
        //}

        //public void Dispose()
        //{
        //    Dispose(true);
        //    GC.SuppressFinalize(this);
        //}

    }
}
