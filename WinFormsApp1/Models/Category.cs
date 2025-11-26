using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WinFormsApp1.Models
{
    public class Category
    {
        [Key]
        public int CategoryID { get; set; }

        [Required]
        [MaxLength(100)]
        public int UserID { get; set; }
        public User User { get; set; }
        public string CategoryName { get; set; }

        // Navigation Property (One-to-Many)
        public virtual ICollection<Note> Notes { get; set; }
    }
}
