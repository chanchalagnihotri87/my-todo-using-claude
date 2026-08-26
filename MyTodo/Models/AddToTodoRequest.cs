using System.ComponentModel.DataAnnotations;

namespace MyTodo.Models
{
    public class AddToTodoRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = "A valid Task id is required.")]
        public int Id { get; set; }
    }
}
