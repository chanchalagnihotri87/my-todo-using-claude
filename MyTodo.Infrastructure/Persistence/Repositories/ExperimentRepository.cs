using MyTodo.Application.Repositories.Interfaces;
using MyTodo.Domain.Entities;
using MyTodo.Infrastructure.Persistence.DbContext;

namespace MyTodo.Infrastructure.Persistence.Repositories
{
    public class ExperimentRepository : BaseRepository<Experiment>, IExperimentRepository
    {
        public ExperimentRepository(MyTodoDbContext context) : base(context)
        {
        }

        public Task<List<Experiment>> GetBySolutionIdAsync(int solutionId)
        {
            return GetOrderedAsync(x => x.SolutionId == solutionId, x => x.SortOrder, x => x.CreatedAt);
        }

        public Task<int> CountBySolutionIdAsync(int solutionId)
        {
            return CountAsync(x => x.SolutionId == solutionId);
        }
    }
}
