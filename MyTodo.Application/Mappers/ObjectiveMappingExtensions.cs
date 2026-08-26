using MyTodo.Application.DTOs;
using MyTodo.Domain.Entities;

namespace MyTodo.Application.Mappers
{
    public static class ObjectiveMappingExtensions
    {
        public static ObjectiveDto ToDto(this Objective objective)
        {
            return new ObjectiveDto
            {
                Id = objective.Id,
                SolutionId = objective.SolutionId,
                Text = objective.Text,
                Status = objective.Status,
                IsTwentyPercent = objective.IsTwentyPercent,
                CompletedAt = objective.CompletedAt,
                SortOrder = objective.SortOrder,
                CreatedAt = objective.CreatedAt
            };
        }
    }
}
