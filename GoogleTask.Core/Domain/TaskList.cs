using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace GoogleTask.Core.Domain
{
    public class TaskList
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Please provide List name.")]
        [MaxLength(100)]
        public string Name { get; set; }

        public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
    }
}