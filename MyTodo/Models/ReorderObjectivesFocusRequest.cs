using System.ComponentModel.DataAnnotations;

namespace MyTodo.Models
{
    public class ReorderObjectivesFocusRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = "A valid id is required.")]
        public int Id { get; set; }

        public bool IsTwentyPercent { get; set; }

        [MinLength(1, ErrorMessage = "At least one id is required to reorder.")]
        public List<int> OrderedIds { get; set; } = new();
    }
}
