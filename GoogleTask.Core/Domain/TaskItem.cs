
using System.ComponentModel.DataAnnotations;


namespace GoogleTask.Core.Domain
{
    public class TaskItem
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Please provide Title.")]
        [MaxLength(400, ErrorMessage = "The Title cannot exceed 400 characters.")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Please provide Description.")]
        [MaxLength(400, ErrorMessage = "The Description cannot exceed 400 characters.")]
        public string? Description { get; set; }  

        [DataType(DataType.Date)]
        public DateTime DueDate { get; set; }

        public bool IsCompleted { get; set; } = false;

        public bool IsStarred { get; set; } = false;

        public int Order { get; set; } = 0;
        [Required]
        public int TaskListId { get; set; }

        public TaskList TaskList { get; set; }
        public int? ParentTaskId { get; set; }
        public TaskItem ParentTask { get; set; }

        public ICollection<TaskItem> SubTasks { get; set; } = new List<TaskItem>();

    }
}
