using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Infrastrucure.Repository
{
    public interface IGRepository<Entity> where Entity : BaseEntity
    {
        void Add(Entity entity);

        void SaveInclude(Entity entity, params string[] properties);

        void Delete(Entity entity);
        void HardDelete(Entity entity);

        IQueryable<Entity> GetAll();
        IQueryable<Entity> GetAllWithDeleted();

        IQueryable<Entity> Get(Expression<Func<Entity, bool>> predicate);

        Entity GetById(int id);
        void Update(Entity item);
    }
}
