using System.ComponentModel.DataAnnotations;

namespace MyTodo.Models
{
    public class ReorderTodosRequest
    {
        [MinLength(1, ErrorMessage = "At least one id is required to reorder.")]
        public List<int> OrderedIds { get; set; } = new();
    }
}
