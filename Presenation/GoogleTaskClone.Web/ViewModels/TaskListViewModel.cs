namespace GoogleTaskClone.Web.ViewModels
{
    public class TaskListViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public int TaskCount { get; set; }
    }
}
