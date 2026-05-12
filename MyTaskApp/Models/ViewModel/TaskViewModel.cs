using MyTaskApp.Models;
using System.ComponentModel.DataAnnotations;

namespace MyTaskApp.Models.ViewModel
{
    public class TaskViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title require hai")]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;


        public string? Description { get; set; }

        public Priority Priority { get; set; } = Priority.Medium;

        [Required(ErrorMessage = "Due date required hai")]
        public DateTime DueDate { get; set; } = DateTime.Today.AddDays(1);
    }
}
