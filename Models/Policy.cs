using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InsuranceAPI.Models
{
    public class Policy
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey("User")]
        public int UserId { get; set; }


        [Required]
        public string PolicyName { get; set; }

        [Required]
        public int Years { get; set; }


        [Required]
        public int Amount { get; set; }

        [Required]
        public DateOnly PDOJ { get; set; }
    }
}
