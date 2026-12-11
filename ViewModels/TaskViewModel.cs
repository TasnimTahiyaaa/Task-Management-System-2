using System.ComponentModel.DataAnnotations;

namespace TaskManagementSystem.ViewModels
{
    public class TaskViewModel
    {
        public int TaskID { get; set; }

        [Required(ErrorMessage = "Task title is required.")]
        public string TaskTitle { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required(ErrorMessage = "Due date is required.")]
        public DateTime? DueDate { get; set; }

        [Required(ErrorMessage = "Priority is required.")]
        public string Priority { get; set; } = string.Empty;

        [Required(ErrorMessage = "Status is required.")]
        public string Status { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a project.")]
        public int? ProjectID { get; set; }
    }
}