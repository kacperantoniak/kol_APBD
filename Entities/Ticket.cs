using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace kol_APBD.Entities
{
    [Table("Ticket")]
    public class Ticket
    {
        [Key]
        public int TicketId { get; set; }
        [MaxLength(50)]
        [Required]
        public string SerialNumber { get; set; } = string.Empty;
        public int SeatNumber { get; set; }

        public ICollection<Ticket_Concert> Concert { get; set; } = [];  
    }
}
