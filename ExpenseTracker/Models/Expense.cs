using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Models
{
    public class Expense
    {
        
        public int Id { get; set; }

        public string? UserId { get; set; }

        [Required(ErrorMessage = "Please enter a title")]
        public string Title { get; set; } = string.Empty;

        [Range(1, 100000, ErrorMessage = "Amount must be between 1 and 100000")]
        public decimal Amount { get; set; }

        public string Category { get; set; } = string.Empty;

        public DateTime Date { get; set; }
    }
}
