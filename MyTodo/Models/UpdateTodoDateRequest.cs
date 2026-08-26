using System.ComponentModel.DataAnnotations;

namespace MyTodo.Models
{
    public class UpdateTodoDateRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = "A valid Todo id is required.")]
        public int Id { get; set; }

        public DateOnly TodoDate { get; set; }
    }
}
