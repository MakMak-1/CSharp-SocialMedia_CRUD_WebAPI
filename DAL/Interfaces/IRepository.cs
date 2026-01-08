namespace DAL.Interfaces;
using DAL.Entities;
using System.Collections.Generic;
using System.Linq.Expressions;

public interface IRepository<TEntity> where TEntity : BaseEntity
{
    IEnumerable<TEntity> GetAll();

    IEnumerable<TEntity> Find(
        Expression<Func<TEntity, bool>> predicate,
        params string[] includeProperties);

    TEntity Get(int id, params string[] includeProperties);

    void Add(TEntity entity);

    void Delete(int id);

    void Update(TEntity entity);
}