namespace DAL.Repositories;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using DAL.Entities;
using DAL.Interfaces;
using Microsoft.EntityFrameworkCore;

public abstract class BaseRepository<TEntity> : IRepository<TEntity>
    where TEntity : BaseEntity
{
    protected readonly SocialNetworkContext _context;
    protected readonly DbSet<TEntity> _dbSet;

    protected BaseRepository(SocialNetworkContext context)
    {
        _context = context;
        _dbSet = context.Set<TEntity>();
    }

    public IEnumerable<TEntity> GetAll()
    {
        return _dbSet.ToList();
    }

    // UPDATED: Find with Includes
    public IEnumerable<TEntity> Find(
        Expression<Func<TEntity, bool>> predicate,
        params string[] includeProperties)
    {
        IQueryable<TEntity> query = _dbSet;

        // Efficiently apply any requested joins
        if (includeProperties != null)
        {
            foreach (var includeProperty in includeProperties)
            {
                // .Include() tells EF to join the table
                query = query.Include(includeProperty);
            }
        }

        return query.Where(predicate).ToList();
    }

    // UPDATED: Get (by ID) with Includes
    public TEntity Get(int id, params string[] includeProperties)
    {
        // Simple case: no includes needed, use Find for performance
        if (includeProperties == null || includeProperties.Length == 0)
        {
            return _dbSet.Find(id);
        }

        // Complex case: we need joins
        IQueryable<TEntity> query = _dbSet;

        foreach (var includeProperty in includeProperties)
        {
            query = query.Include(includeProperty);
        }

        // We use FirstOrDefault because Find() doesn't support Include()
        return query.FirstOrDefault(e => e.Id == id);
    }

    public void Add(TEntity entity)
    {
        _dbSet.Add(entity);
    }

    public void Delete(int id)
    {
        var entity = _dbSet.Find(id);
        if (entity != null)
        {
            _dbSet.Remove(entity);
        }
    }

    public void Update(TEntity entity)
    {
        _dbSet.Attach(entity);
        _context.Entry(entity).State = EntityState.Modified;
    }
}