using Microsoft.EntityFrameworkCore;
using MyTodo.Application.Repositories.Interfaces;
using MyTodo.Domain.Entities;
using MyTodo.Infrastructure.Persistence.DbContext;

namespace MyTodo.Infrastructure.Persistence.Repositories
{
    public class ProblemStatusOrderRepository : BaseRepository<ProblemStatusOrder>, IProblemStatusOrderRepository
    {
        public ProblemStatusOrderRepository(MyTodoDbContext context) : base(context)
        {
        }

        public async Task<List<ProblemStatusOrder>> GetAllOrderedAsync()
        {
            return await _dbSet.AsNoTracking().OrderBy(x => x.SortOrder).ToListAsync();
        }
    }
}
