using System.ComponentModel.DataAnnotations;
using MyTodo.Domain.Shared.Enums;

namespace MyTodo.Models
{
    public class UpdateTodoTaskStatusRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = "A valid Task id is required.")]
        public int Id { get; set; }

        [EnumDataType(typeof(TodoStatus), ErrorMessage = "Invalid task status.")]
        public TodoStatus Status { get; set; }
    }
}
