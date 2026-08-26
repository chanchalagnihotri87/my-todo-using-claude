using System.ComponentModel.DataAnnotations;

namespace MyTodo.Models
{
    public class UpdateTaskSprintRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = "A valid Task id is required.")]
        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "A valid Sprint must be selected.")]
        public int? SprintId { get; set; }
    }
}
