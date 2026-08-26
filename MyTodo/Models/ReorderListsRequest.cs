using System.ComponentModel.DataAnnotations;

namespace MyTodo.Models
{
    public class ReorderListsRequest
    {
        [MinLength(1, ErrorMessage = "At least one status is required to reorder.")]
        public List<string> OrderedStatuses { get; set; } = new();
    }
}
