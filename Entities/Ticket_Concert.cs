using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace kol_APBD.Entities
{
    [Table("Ticket_Concert")]
    public class Ticket_Concert
    {
        [Key]
        public int TicketConcertId { get; set; }
        public int TicketId { get; set; }
        public int ConcertId { get; set;}
        [Column(TypeName ="decimal(10,2)")]
        public decimal Price { get; set; }

        public ICollection<Purchased_Ticket> Tickets { get; set; } = [];
        [ForeignKey(nameof(TicketId))]
        public Ticket Ticket { get; set; }
        [ForeignKey(nameof(ConcertId))]
        public Concert Concert { get; set; }
    }
}
