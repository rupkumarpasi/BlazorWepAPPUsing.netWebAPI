using System.ComponentModel.DataAnnotations;

namespace ToDOListCRUDWebAPI.Models
{
    public class TodoTask
    {
        [Key]
        public int Id { get; set; }  // Primary key

        [Required(ErrorMessage = "Title is required")]
        [StringLength(100, ErrorMessage = "Title cannot exceed 100 characters")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Due date is required")]
        public DateTime DueDate { get; set; }

        [Required]
        public bool IsCompleted { get; set; } = false;// Default to not completed
    }
}

