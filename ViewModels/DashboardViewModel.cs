namespace TaskManagementSystem.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalProjects { get; set; }

        public int TotalTasks { get; set; }

        public int CompletedTasks { get; set; }

        public int OverdueTasks { get; set; }
    }
}