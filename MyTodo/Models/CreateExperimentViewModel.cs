using System.ComponentModel.DataAnnotations;

namespace MyTodo.Models
{
    public class CreateExperimentViewModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "A valid Solution must be selected.")]
        public int SolutionId { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }
    }
}
