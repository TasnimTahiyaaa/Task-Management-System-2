using System.ComponentModel.DataAnnotations;

namespace TaskManagementSystem.ViewModels
{
    public class ProjectViewModel
    {
        [Required(ErrorMessage = "Project name is required.")]
        [StringLength(100, ErrorMessage = "Project name cannot exceed 100 characters.")]
        public string ProjectName { get; set; } = string.Empty;


        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string? Description { get; set; }


        [Required(ErrorMessage = "Deadline is required.")]
        public DateTime? Deadline { get; set; }


        [Required(ErrorMessage = "Priority is required.")]
        public string Priority { get; set; } = string.Empty;


        [Required(ErrorMessage = "Status is required.")]
        public string Status { get; set; } = string.Empty;
    }
}