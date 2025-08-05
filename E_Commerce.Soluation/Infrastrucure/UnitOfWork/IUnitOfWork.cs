using Domain.Models;
using Infrastrucure.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastrucure.UnitOfWork
{
    public interface IUnitOfWork :IAsyncDisposable
    {
        IGRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity;
        Task<int> CompleteAsync();
    }
}
