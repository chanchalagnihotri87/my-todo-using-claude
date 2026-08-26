using Microsoft.Extensions.Logging;
using MyTodo.Application.DTOs;
using MyTodo.Application.Extensions;
using MyTodo.Application.Mappers;
using MyTodo.Application.Repositories.Interfaces;
using MyTodo.Application.Services.Interfaces;
using MyTodo.Domain.Entities;

namespace MyTodo.Application.Services
{
    public class SprintService : ISprintService
    {
        private readonly ISprintRepository _sprintRepository;
        private readonly ILogger<SprintService> _logger;

        public SprintService(ISprintRepository sprintRepository, ILogger<SprintService> logger)
        {
            _sprintRepository = sprintRepository;
            _logger = logger;
        }

        public async Task<List<SprintDto>> GetAllAsync()
        {
            var sprints = await _sprintRepository.GetAllAsync();
            return sprints.Select(x => x.ToDto()).ToList();
        }

        public async Task<SprintDto> CreateAsync(CreateSprintDto createSprintDto)
        {
            var sprint = new Sprint
            {
                Name = createSprintDto.Name,
                Description = createSprintDto.Description,
                StartDate = createSprintDto.StartDate,
                EndDate = createSprintDto.EndDate,
                CreatedAt = DateTime.UtcNow
            };

            await _sprintRepository.AddAsync(sprint);

            _logger.LogInformation("Sprint {SprintId} created", sprint.Id);

            return sprint.ToDto();
        }

        public async Task<SprintDto?> GetByIdAsync(int id)
        {
            var sprint = await _sprintRepository.GetByIdAsync(id);
            return sprint == null ? null : sprint.ToDto();
        }

        public async Task<SprintDto?> GetCurrentAsync()
        {
            var sprint = await _sprintRepository.GetCurrentAsync(DateTime.UtcNow.Date);
            return sprint == null ? null : sprint.ToDto();
        }

        public async Task<SprintDto?> UpdateAsync(UpdateSprintDto updateSprintDto)
        {
            var sprint = await _sprintRepository.GetByIdAsync(updateSprintDto.Id);
            if (_logger.LogIfNotFound(sprint, "Sprint", updateSprintDto.Id, "for update"))
            {
                return null;
            }

            sprint.Name = updateSprintDto.Name;
            sprint.Description = updateSprintDto.Description;
            sprint.StartDate = updateSprintDto.StartDate;
            sprint.EndDate = updateSprintDto.EndDate;
            sprint.UpdatedAt = DateTime.UtcNow;
            await _sprintRepository.UpdateAsync(sprint);

            return sprint.ToDto();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var sprint = await _sprintRepository.GetByIdAsync(id);
            if (_logger.LogIfNotFound(sprint, "Sprint", id, "for delete"))
            {
                return false;
            }

            await _sprintRepository.DeleteAsync(sprint);

            _logger.LogInformation("Sprint {SprintId} deleted", id);

            return true;
        }
    }
}
