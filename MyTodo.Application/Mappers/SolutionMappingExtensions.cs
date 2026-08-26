using MyTodo.Application.DTOs;
using MyTodo.Domain.Entities;

namespace MyTodo.Application.Mappers
{
    public static class SolutionMappingExtensions
    {
        public static SolutionDto ToDto(this Solution solution, Dictionary<int, (int Total, int Completed)>? counts = null)
        {
            var count = (Total: 0, Completed: 0);
            counts?.TryGetValue(solution.Id, out count);

            return new SolutionDto
            {
                Id = solution.Id,
                Name = solution.Name,
                Description = solution.Description,
                ProblemId = solution.ProblemId,
                IsTwentyPercent = solution.IsTwentyPercent,
                SortOrder = solution.SortOrder,
                Status = solution.Status,
                CreatedAt = solution.CreatedAt,
                UpdatedAt = solution.UpdatedAt,
                TotalObjectivesCount = count.Total,
                CompletedObjectivesCount = count.Completed
            };
        }
    }
}
