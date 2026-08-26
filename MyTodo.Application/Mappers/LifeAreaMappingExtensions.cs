using MyTodo.Application.DTOs;
using MyTodo.Domain.Entities;

namespace MyTodo.Application.Mappers
{
    public static class LifeAreaMappingExtensions
    {
        public static LifeAreaDto ToDto(this LifeArea lifeArea)
        {
            return new LifeAreaDto
            {
                Id = lifeArea.Id,
                Name = lifeArea.Name,
                Description = lifeArea.Description,
                CreatedAt = lifeArea.CreatedAt,
                UpdatedAt = lifeArea.UpdatedAt
            };
        }
    }
}
