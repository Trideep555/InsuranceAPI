using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace InsuranceAPI.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Username {  get; set; }

        [Required]
        [MinLength(10)]
        public string Password { get; set; }

        [Required]
        public DateOnly DOJ { get; set; }


        [Required] 
        public string Address { get; set; }

        [AllowNull]
        [MinLength(10)]
        public string PhoneNumber { get; set; }


        [Required]
        public string Email { get; set; }

        [Required]
        [AllowedValues(['M','F','O'])]
        public char Gender { get; set; }

    }
}
