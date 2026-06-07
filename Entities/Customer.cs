using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace kol_APBD.Entities
{
    [Table("Customer")]
    public class Customer
    {
        [Key]
        public int CustomerId { get; set; }
        [MaxLength(50)]
        [Required]
        public string FirstName { get; set; } = string.Empty;
        [MaxLength(100)]
        [Required]
        public string LastName { get; set; } = string.Empty;
        [MaxLength(100)]
        public string? PhoneNumber { get; set; }

        public ICollection<Purchased_Ticket> Tickets { get; set; } = [];
    }
}
