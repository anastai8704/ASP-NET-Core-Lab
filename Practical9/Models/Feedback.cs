using System;
using System.ComponentModel.DataAnnotations;

namespace Practical9.Models
{
    public class Feedback
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Message { get; set; }

        public DateTime Date { get; set; }
    }
}