using MVCTask.Entity;
using System.Linq.Expressions;

namespace MVCTask.Repository
{
    public class TrainerReposetory
    {

            public void Add(Trainer entity, CancellationToken ct = default)
            {
                Add(entity);
            }

            public void Update(Trainer  entity, CancellationToken ct = default)
            {

                Update(entity);
            }

            public void Delete(Trainer entity, CancellationToken ct = default)
            {

                Delete(entity);
            }

           

            public Task<bool> AnyAsync(Expression<Func<Trainer, bool>> predicte, CancellationToken ct = default)
            {
                return AnyAsync(predicte);
            }

            public async Task<Trainer?> FirstOrDefaultAsync(Expression<Func<Trainer, bool>> predicte, bool tracking = false, CancellationToken ct = default)
            {
                IQueryable<Trainer> query = tracking ?  : AsNoTracking();

                return await query.FirstOrDefaultAsync(predicte, ct);
            }
        }
    }

}
}
