using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Text;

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
        public string? Description { get; set; }  // nullable is fine

        [DataType(DataType.Date)]
        public DateTime DueDate { get; set; }

        public bool IsCompleted { get; set; } = false;

        public bool IsStarred { get; set; } = false;

        // 🔥 FOREIGN KEY (IMPORTANT)
        [Required]
        public int TaskListId { get; set; }

        // 🔥 NAVIGATION PROPERTY
        public TaskList TaskList { get; set; }

    }
}
