using MyTodo.Application.DTOs;
using MyTodo.Domain.Entities;
using MyTodo.Domain.Shared.Enums;

namespace MyTodo.Application.Mappers
{
    public static class TodoMappingExtensions
    {
        public static TodoDto ToDto(this Todo todo)
        {
            return new TodoDto
            {
                Id = todo.Id,
                TodoTaskId = todo.TodoTaskId,
                TodoTaskName = todo.TodoTask?.Name ?? string.Empty,
                TaskStatus = todo.TodoTask?.Status ?? TodoStatus.Pending,
                ObjectiveId = todo.TodoTask?.ObjectiveId ?? 0,
                ObjectiveText = todo.TodoTask?.Objective?.Text ?? string.Empty,
                SprintName = todo.TodoTask?.Sprint?.Name,
                TodoDate = todo.TodoDate,
                IsUrgent = todo.IsUrgent,
                IsImportant = todo.IsImportant,
                IsFrog = todo.IsFrog,
                SortOrder = todo.SortOrder,
                CompletedAt = todo.TodoTask?.CompletedAt,
                CreatedAt = todo.CreatedAt,
                UpdatedAt = todo.UpdatedAt
            };
        }
    }
}
