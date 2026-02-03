using System.ComponentModel.DataAnnotations;

namespace UserManagmentWebsite.Models
{
    public class User
    {
       
            public int Id { get; set; }

            [Required]
            public string FullName { get; set; }

            [Required]
            [EmailAddress]
            public string Email { get; set; }

            [Required]
            public string Phone { get; set; }

            [Required]
            public DateTime DateOfBirth { get; set; }
        }
    }