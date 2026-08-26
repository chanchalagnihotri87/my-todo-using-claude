using MyTodo.Application.DTOs;
using MyTodo.Domain.Entities;

namespace MyTodo.Application.Mappers
{
    public static class ExperimentMappingExtensions
    {
        public static ExperimentDto ToDto(this Experiment experiment)
        {
            return new ExperimentDto
            {
                Id = experiment.Id,
                SolutionId = experiment.SolutionId,
                Name = experiment.Name,
                Description = experiment.Description,
                Status = experiment.Status,
                SortOrder = experiment.SortOrder,
                CreatedAt = experiment.CreatedAt,
                LastUpdatedAt = experiment.LastUpdatedAt
            };
        }
    }
}
