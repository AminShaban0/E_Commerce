using Domain.Models;
using Infrastrucure.Context;
using Infrastrucure.Repository;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastrucure.UnitOfWork
{
    public class UnitOfWork :IUnitOfWork
    {
        private readonly DBContext _dbContext;

        public UnitOfWork(DBContext dbContext)
        {
            _dbContext = dbContext;
            repoistories = new Hashtable();

        }
        Hashtable repoistories;

        public async Task<int> CompleteAsync()
        {
            return await _dbContext.SaveChangesAsync();
        }

        public async ValueTask DisposeAsync()
        {
            await _dbContext.DisposeAsync();
        }

        public IGRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity
        {
            var key = typeof(TEntity).Name;
            if (!repoistories.ContainsKey(key))
            {
                var repository = new GRepository<TEntity>(_dbContext);
                repoistories.Add(key, repository);
            }
            return repoistories[key] as IGRepository<TEntity>;

        }
    
}
}
