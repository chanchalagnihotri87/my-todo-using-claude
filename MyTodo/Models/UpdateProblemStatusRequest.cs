using System.ComponentModel.DataAnnotations;

namespace MyTodo.Models
{
    public class UpdateProblemStatusRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = "A valid Problem id is required.")]
        public int Id { get; set; }

        [Required]
        public string Status { get; set; } = string.Empty;
    }
}
