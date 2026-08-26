using System.ComponentModel.DataAnnotations;

namespace MyTodo.Models
{
    public class ReorderExperimentsRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = "A valid id is required.")]
        public int Id { get; set; }

        [Required]
        public string Status { get; set; } = string.Empty;

        [MinLength(1, ErrorMessage = "At least one id is required to reorder.")]
        public List<int> OrderedIds { get; set; } = new();
    }
}
