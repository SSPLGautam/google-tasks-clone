using System.ComponentModel.DataAnnotations;
using GoogleTask.Core.Domain;

namespace GoogleTaskClone.Web.ViewModels
{
    public class TaskViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(400, ErrorMessage = "Title cannot exceed 400 characters")]
        public string Title { get; set; } = string.Empty;

        [StringLength(400, ErrorMessage = "Description cannot exceed 400 characters")]
        public string? Description { get; set; }

        public DateTime? DueDate { get; set; }

        [Required]
        public int TaskListId { get; set; }

        public bool IsCompleted { get; set; }
        public bool IsStarred { get; set; }
    
        public TaskList TaskList { get; set; }
        public int? ParentTaskId { get; set; }
        public List<TaskViewModel> SubTasks { get; set; } = new();

    }
}
