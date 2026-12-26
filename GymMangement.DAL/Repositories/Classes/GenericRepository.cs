using GymMangement.DAL.Data.DbContexts;
using GymMangement.DAL.Data.Models;
using GymMangement.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace GymMangement.DAL.Repositories.Classes
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity, new()
    {

        private readonly GymDbContext _dbcontext;
        private readonly DbSet<TEntity> _Set;

        public GenericRepository(GymDbContext dbContext)
        {
            _dbcontext = dbContext;
            _Set = _dbcontext.Set<TEntity>();
        }

        public  void Add(TEntity entity)
        {
            _Set.Add(entity);
        }
        public  void Delete(TEntity entity)
        {
            _Set.Remove(entity);
        }
        public  void Update(TEntity entity)
        {
            _Set.Update(entity);

        }
        public Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        {
            return _Set.AsNoTracking().AnyAsync(predicate, ct);
        }
        public async Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, bool Tracking = false, CancellationToken ct = default)
        {
           IQueryable<TEntity> Query = Tracking ? _Set : _Set.AsNoTracking();
            return await Query.FirstOrDefaultAsync(predicate);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(Expression<Func<TEntity, bool>>? predicate = null, bool Tracking = false, CancellationToken ct = default)
        {
            IQueryable<TEntity> Query = Tracking ? _Set : _Set.AsNoTracking();
            if (predicate is not null) Query = Query.Where(predicate);
            return await Query.ToListAsync(ct);
        }

        public async Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _Set.FindAsync(id, ct);
        }

        public async Task<int> CountAsync(Expression<Func<TEntity, bool>>? Condition  = null, CancellationToken ct = default)
        {
        return Condition == null ? await _Set.AsNoTracking().CountAsync(ct) : await _Set.AsNoTracking().CountAsync(Condition, ct);
        }
    }
}
