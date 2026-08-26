using MyTodo.Domain.Entities;

namespace MyTodo.Application.Repositories.Interfaces
{
    public interface IProblemStatusOrderRepository : IBaseRepository<ProblemStatusOrder>
    {
        Task<List<ProblemStatusOrder>> GetAllOrderedAsync();
    }
}
