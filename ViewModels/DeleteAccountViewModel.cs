using System.ComponentModel.DataAnnotations;

namespace TaskManagementSystem.ViewModels
{
    public class DeleteAccountViewModel
    {
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}