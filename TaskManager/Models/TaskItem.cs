using System.ComponentModel.DataAnnotations;
// Task не работает нужен TaskItem!!!
namespace TaskManager.Models
{
    public class TaskItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Category { get; set; } = string.Empty;

        [MaxLength(20)]
        public string Priority { get; set; } = string.Empty;

        [MaxLength(20)]
        public string Status { get; set; } = string.Empty;
    }
}