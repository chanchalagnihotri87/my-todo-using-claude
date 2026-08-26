using Microsoft.Extensions.Logging;
using MyTodo.Application.DTOs;
using MyTodo.Application.Extensions;
using MyTodo.Application.Mappers;
using MyTodo.Application.Repositories.Interfaces;
using MyTodo.Application.Services.Common;
using MyTodo.Application.Services.Interfaces;
using MyTodo.Domain.Entities;
using MyTodo.Domain.Shared.Enums;

namespace MyTodo.Application.Services
{
    public class ObjectiveService : IObjectiveService
    {
        private readonly IObjectiveRepository _objectiveRepository;
        private readonly ILogger<ObjectiveService> _logger;

        public ObjectiveService(IObjectiveRepository objectiveRepository, ILogger<ObjectiveService> logger)
        {
            _objectiveRepository = objectiveRepository;
            _logger = logger;
        }

        public async Task<List<ObjectiveDto>> GetBySolutionIdAsync(int solutionId)
        {
            var objectives = await _objectiveRepository.GetBySolutionIdAsync(solutionId);
            return objectives.Select(x => x.ToDto()).ToList();
        }

        public async Task<List<ObjectiveDto>> GetAllAsync()
        {
            var objectives = await _objectiveRepository.GetAllAsync();
            return objectives.Select(x => x.ToDto()).ToList();
        }

        public async Task<ObjectiveDto?> GetByIdAsync(int id)
        {
            var objective = await _objectiveRepository.GetByIdAsync(id);
            return objective == null ? null : objective.ToDto();
        }

        public async Task<ObjectiveDto> CreateAsync(CreateObjectiveDto createObjectiveDto)
        {
            var count = await _objectiveRepository.CountBySolutionIdAsync(createObjectiveDto.SolutionId);

            var objective = new Objective
            {
                SolutionId = createObjectiveDto.SolutionId,
                Text = createObjectiveDto.Text,
                SortOrder = count,
                CreatedAt = DateTime.UtcNow
            };

            await _objectiveRepository.AddAsync(objective);

            _logger.LogInformation("Objective {ObjectiveId} created for solution {SolutionId}", objective.Id, objective.SolutionId);

            return objective.ToDto();
        }

        public async Task<ObjectiveDto?> UpdateAsync(UpdateObjectiveDto updateObjectiveDto)
        {
            var objective = await _objectiveRepository.GetByIdAsync(updateObjectiveDto.Id);
            if (_logger.LogIfNotFound(objective, "Objective", updateObjectiveDto.Id, "for update"))
            {
                return null;
            }

            if (objective.Status != updateObjectiveDto.Status)
            {
                _logger.LogInformation("Objective {ObjectiveId} status changed from {OldStatus} to {NewStatus}", objective.Id, objective.Status, updateObjectiveDto.Status);
            }

            objective.Text = updateObjectiveDto.Text;
            objective.Status = updateObjectiveDto.Status;
            objective.CompletedAt = updateObjectiveDto.Status == ObjectiveStatus.Completed ? DateTime.UtcNow : null;
            await _objectiveRepository.UpdateAsync(objective);

            return objective.ToDto();
        }

        public async Task<bool> ReorderAsync(int id, ObjectiveStatus status, List<int> orderedIds)
        {
            var anchorFound = await ReorderHelper.ReindexAsync(
                _objectiveRepository,
                x => x.Id,
                orderedIds,
                (entity, index) => entity.SortOrder = index,
                anchorId: id,
                applyToAnchor: entity =>
                {
                    entity.Status = status;
                    entity.CompletedAt = status == ObjectiveStatus.Completed ? DateTime.UtcNow : null;
                });

            if (!anchorFound)
            {
                _logger.LogWarning("Objective {ObjectiveId} not found as reorder anchor", id);
            }

            return anchorFound;
        }

        public async Task<bool> ReorderFocusAsync(int id, bool isTwentyPercent, List<int> orderedIds)
        {
            var anchorFound = await ReorderHelper.ReindexAsync(
                _objectiveRepository,
                x => x.Id,
                orderedIds,
                (entity, index) => entity.SortOrder = index,
                anchorId: id,
                applyToAnchor: entity => entity.IsTwentyPercent = isTwentyPercent);

            if (!anchorFound)
            {
                _logger.LogWarning("Objective {ObjectiveId} not found as reorder-focus anchor", id);
            }

            return anchorFound;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var objective = await _objectiveRepository.GetByIdAsync(id);
            if (_logger.LogIfNotFound(objective, "Objective", id, "for delete"))
            {
                return false;
            }

            await _objectiveRepository.DeleteAsync(objective);

            _logger.LogInformation("Objective {ObjectiveId} deleted", id);

            return true;
        }
    }
}
