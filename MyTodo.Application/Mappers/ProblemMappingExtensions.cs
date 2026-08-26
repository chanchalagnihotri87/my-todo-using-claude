using MyTodo.Application.DTOs;
using MyTodo.Domain.Entities;

namespace MyTodo.Application.Mappers
{
    public static class ProblemMappingExtensions
    {
        public static ProblemDto ToDto(this Problem problem)
        {
            return new ProblemDto
            {
                Id = problem.Id,
                Name = problem.Name,
                Description = problem.Description,
                Status = problem.Status,
                IsUrgent = problem.IsUrgent,
                IsImportant = problem.IsImportant,
                CreatedAt = problem.CreatedAt,
                UpdatedAt = problem.UpdatedAt,
                LifeAreaId = problem.LifeAreaId
            };
        }
    }
}
