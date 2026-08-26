using System.ComponentModel.DataAnnotations;

namespace MyTodo.Models
{
    public class CreateTodoTaskViewModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "A valid Objective must be selected.")]
        public int ObjectiveId { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;
    }
}
