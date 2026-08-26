using Microsoft.Extensions.Logging;
using MyTodo.Application.Repositories.Interfaces;
using MyTodo.Application.Services.Interfaces;
using MyTodo.Domain.Entities;
using MyTodo.Domain.Shared.Enums;

namespace MyTodo.Application.Services
{
    public class ProblemStatusOrderService : IProblemStatusOrderService
    {
        private readonly IProblemStatusOrderRepository _repository;
        private readonly ILogger<ProblemStatusOrderService> _logger;

        public ProblemStatusOrderService(IProblemStatusOrderRepository repository, ILogger<ProblemStatusOrderService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<List<ProblemStatus>> GetOrderAsync()
        {
            var saved = await _repository.GetAllOrderedAsync();
            var order = saved.Select(x => x.Status).ToList();

            foreach (ProblemStatus status in Enum.GetValues<ProblemStatus>())
            {
                if (!order.Contains(status))
                {
                    order.Add(status);
                }
            }

            return order;
        }

        public async Task ReorderAsync(List<ProblemStatus> orderedStatuses)
        {
            var existing = await _repository.GetAllAsync();

            var toAdd = new List<ProblemStatusOrder>();
            var toUpdate = new List<ProblemStatusOrder>();

            for (var index = 0; index < orderedStatuses.Count; index++)
            {
                var row = existing.FirstOrDefault(x => x.Status == orderedStatuses[index]);
                if (row == null)
                {
                    toAdd.Add(new ProblemStatusOrder { Status = orderedStatuses[index], SortOrder = index });
                }
                else
                {
                    row.SortOrder = index;
                    toUpdate.Add(row);
                }
            }

            if (toAdd.Count > 0)
            {
                await _repository.AddRangeAsync(toAdd);
            }

            if (toUpdate.Count > 0)
            {
                await _repository.UpdateRangeAsync(toUpdate);
            }

            _logger.LogInformation("Problem status order updated to {OrderedStatuses}", string.Join(",", orderedStatuses));
        }
    }
}
