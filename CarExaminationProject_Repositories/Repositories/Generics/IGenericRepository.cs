using CarExaminationProject_Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace CarExaminationProject_Repositories.Repositories.Generics
{
    public interface IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        Task<TEntity?> GetByIdAsync(int id);
        Task<List<TEntity>> GetAllAsync();
        Task AddAsync(TEntity entity);
        Task Update(TEntity entity);
        Task SoftDeleteAsync(int id);
        IQueryable<TEntity> GetAllQueryable(Expression<Func<TEntity, bool>>? predicate = null, bool tracking = true);
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
