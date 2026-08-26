using MyTodo.Application.DTOs;
using MyTodo.Domain.Entities;

namespace MyTodo.Application.Mappers
{
    public static class TodoTaskMappingExtensions
    {
        public static TodoTaskDto ToDto(this TodoTask task)
        {
            return new TodoTaskDto
            {
                Id = task.Id,
                ObjectiveId = task.ObjectiveId,
                Name = task.Name,
                Status = task.Status,
                CompletedAt = task.CompletedAt,
                SprintId = task.SprintId,
                SprintName = task.Sprint?.Name,
                ObjectiveText = task.Objective?.Text,
                TodoId = task.Todo?.Id,
                TodoDate = task.Todo?.TodoDate,
                CreatedAt = task.CreatedAt,
                UpdatedAt = task.UpdatedAt
            };
        }
    }
}
