using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using GoogleTask.Core.Domain;
using Microsoft.EntityFrameworkCore;

namespace GooglTask.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
        public DbSet<TaskItem> TasksItems { get; set; }
        public DbSet<TaskList> TaskLists { get; set; }

    }
}
