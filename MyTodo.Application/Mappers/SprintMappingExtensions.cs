using MyTodo.Application.DTOs;
using MyTodo.Domain.Entities;

namespace MyTodo.Application.Mappers
{
    public static class SprintMappingExtensions
    {
        public static SprintDto ToDto(this Sprint sprint)
        {
            return new SprintDto
            {
                Id = sprint.Id,
                Name = sprint.Name,
                Description = sprint.Description,
                StartDate = sprint.StartDate,
                EndDate = sprint.EndDate,
                CreatedAt = sprint.CreatedAt,
                UpdatedAt = sprint.UpdatedAt
            };
        }
    }
}
