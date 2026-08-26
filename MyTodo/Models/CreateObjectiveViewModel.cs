using System.ComponentModel.DataAnnotations;

namespace MyTodo.Models
{
    public class CreateObjectiveViewModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "A valid Solution must be selected.")]
        public int SolutionId { get; set; }

        [Required]
        [StringLength(300)]
        public string Text { get; set; } = string.Empty;
    }
}
