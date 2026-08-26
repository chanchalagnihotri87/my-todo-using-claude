using MyTodo.Application.Repositories.Interfaces;
using MyTodo.Domain.Entities;
using MyTodo.Infrastructure.Persistence.DbContext;

namespace MyTodo.Infrastructure.Persistence.Repositories
{
    public class SolutionRepository : BaseRepository<Solution>, ISolutionRepository
    {
        public SolutionRepository(MyTodoDbContext context) : base(context)
        {
        }

        public Task<List<Solution>> GetByProblemIdAsync(int problemId)
        {
            return GetOrderedAsync(x => x.ProblemId == problemId, x => x.SortOrder, x => x.Name);
        }
    }
}
