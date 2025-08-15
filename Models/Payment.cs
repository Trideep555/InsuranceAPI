using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InsuranceAPI.Models
{
    public class Payment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey("Policy")]
        public int PolicyId { get; set; }

        [Required]
        public DateOnly Date {  get; set; }

        public string Month {  get; set; }

    }
}
