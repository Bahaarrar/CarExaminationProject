using CarExaminationProject_Domain.Entities;
using CarExaminationProject_Repositories.Migrations;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace CarExaminationProject_Repositories.Repositories.Generics
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        protected readonly AppDbContext _context;
        protected readonly DbSet<TEntity> _dbSet;
        public GenericRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<TEntity>();


        }
        public async Task AddAsync(TEntity entity)
        {
            //await _context.Set<TEntity>().AddAsync(entity);
            await _dbSet.AddAsync(entity);

        }

        public async Task<List<TEntity>> GetAllAsync()
        {
            return await _context.Set<TEntity>().Where(x => !x.IsDeleted).ToListAsync();
        }

        public IQueryable<TEntity> GetAllQueryable(Expression<Func<TEntity, bool>>? predicate = null, bool tracking = true)
        {

            IQueryable<TEntity> query = _dbSet;

            if (!tracking)
                query = query.AsNoTracking();

            if (predicate != null)
                query = query.Where(predicate);

            return query;
        }

        public async Task<TEntity?> GetByIdAsync(int id)
        {
            return await _context.Set<TEntity>().FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
            //return await _dbSet.FindAsync(id);
            //return await _context.SaveChangesAsync();

        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = _context.ChangeTracker.Entries<BaseEntity>().Where(e => e.State == EntityState.Modified);

            foreach (var entry in entries)
            {
                entry.Entity.UpdatedAt = DateTime.UtcNow;
            }

            return await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task SoftDeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);
            if (entity != null)
            {
                entity.IsDeleted = true;
                entity.IsActive = false;
                _dbSet.Update(entity);
            }
        }

        public async Task Update(TEntity entity)
        {
            /* _dbSet.Attach(entity);
             _context.Entry(entity).State = EntityState.Modified;
             await _context.SaveChangesAsync();*/

            entity.UpdatedAt = DateTime.UtcNow;

            _dbSet.Update(entity);

        }
    }
}
