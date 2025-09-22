using System.ComponentModel.DataAnnotations;

namespace CodeChallenge.Models
{
    public class NewReportDto
    {
        [Required(ErrorMessage = "Title is required")]
        [MaxLength(200, ErrorMessage = "Max Title for status is 200 characters")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Content is required")]
        public string Content { get; set; }

        [Required(ErrorMessage = "Status is required")]
        [MaxLength(50, ErrorMessage = "Max Length for status is 50 characters")]
        public string Status { get; set; }
    }
}
